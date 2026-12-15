using System.Text.Json;

namespace CoreWebAPI.Services
{
    public interface ISapServiceLayer
    {
        Task LoginAsync();
        Task<string> GetAsync(string endpoint);
        Task<JsonElement> GetValueAsync(string endpoint);
        Task<string> PostAsync(string endpoint, object data);
    }
}
