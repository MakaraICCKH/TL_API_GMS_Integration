
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace CoreWebAPI.Services
{
    public class SapServiceLayer : ISapServiceLayer
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        private string? _sessionId;
        private string? _routeId;
        private readonly SemaphoreSlim _loginLock = new(1, 1);

        public SapServiceLayer(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient("SapB1");
            _configuration = configuration;
        }
        private async Task EnsureLoginAsync()
        {
            if (!string.IsNullOrEmpty(_sessionId))
                return;

            await _loginLock.WaitAsync();
            try
            {
                // Another request may have logged in while we were waiting
                if (!string.IsNullOrEmpty(_sessionId))
                    return;

                await LoginAsync();
            }
            finally
            {
                _loginLock.Release();
            }
        }
        public async Task LoginAsync()
        {
            var sap = _configuration.GetSection("SapB1");
            var loginData = new
            {
                CompanyDB = sap["CompanyDB"],
                UserName = sap["UserName"],
                Password = sap["Password"]
            };

            var content = new StringContent(JsonSerializer.Serialize(loginData),Encoding.UTF8,"application/json");
            var response = await _httpClient.PostAsync($"{sap["BaseUrl"]}/Login",content);
            response.EnsureSuccessStatusCode();

            _sessionId = null;
            _routeId = null;
            if (response.Headers.TryGetValues("Set-Cookie", out var cookies))
            {
                foreach (var cookie in cookies)
                {
                    if (cookie.StartsWith("B1SESSION="))
                    {
                        _sessionId = cookie.Split(';')[0].Replace("B1SESSION=", "");
                    }

                    if (cookie.StartsWith("ROUTEID="))
                    {
                        _routeId = cookie.Split(';')[0].Replace("ROUTEID=", "");
                    }
                }
            }

            if (string.IsNullOrEmpty(_sessionId))
                throw new Exception("SAP login succeeded but B1SESSION was not returned.");
        }
        public async Task<string> GetAsync(string endpoint)
        {
            await EnsureLoginAsync();
            var sap = _configuration.GetSection("SapB1");

            if (string.IsNullOrEmpty(_sessionId))
            {
                await LoginAsync();
            }
            using var request = new HttpRequestMessage(HttpMethod.Get,$"{sap["BaseUrl"]}{endpoint}");

            request.Headers.Add("Cookie",$"B1SESSION={_sessionId}; ROUTEID={_routeId}");
            var response = await _httpClient.SendAsync(request);

            // SAP session expired
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                response.Dispose();
                await _loginLock.WaitAsync();
                try
                {
                    _sessionId = null;
                    _routeId = null;
                    await LoginAsync();
                }
                finally
                {
                    _loginLock.Release();
                }

                using var retryRequest = new HttpRequestMessage(HttpMethod.Get,$"{sap["BaseUrl"]}{endpoint}");
                retryRequest.Headers.Add("Cookie",$"B1SESSION={_sessionId}; ROUTEID={_routeId}");
                response = await _httpClient.SendAsync(retryRequest);
            }
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<JsonElement> GetValueAsync(string endpoint)
        {
            var result = await GetAsync(endpoint);
            using var doc = JsonDocument.Parse(result);
            return doc.RootElement.GetProperty("value").Clone();
        }
        public async Task<string> PostAsync(string endpoint,object data)
        {
            if (string.IsNullOrEmpty(_sessionId))
            {
                await LoginAsync();
            }

            var sap = _configuration.GetSection("SapB1");
            var content = new StringContent(JsonSerializer.Serialize(data),Encoding.UTF8,"application/json");
            using var request = new HttpRequestMessage(HttpMethod.Post,$"{sap["BaseUrl"]}{endpoint}");

            request.Content = content;
            request.Headers.Add("Cookie",$"B1SESSION={_sessionId}; ROUTEID={_routeId}");

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
    }

}
