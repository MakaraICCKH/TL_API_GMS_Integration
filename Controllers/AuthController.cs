using CoreWebAPI.Data;
using CoreWebAPI.Data.Token;
using CoreWebAPI.Model;
using CoreWebAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text;
using System.Text.Json;

namespace CoreWebAPI.Controllers
{
    [ApiController]
    [Route("Api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtTokenGenerater _tokenGenerater;
        private readonly JwtSettings _jwtSettings;
        private readonly ISapServiceLayer _sap;
        public AuthController(JwtTokenGenerater tokenGenerater, JwtSettings jwtSettings, ISapServiceLayer sap)
        {
            _tokenGenerater = tokenGenerater;
            _jwtSettings = jwtSettings;
            _sap = sap;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] Login user)
        {
            try
            {
                if (user == null || string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
                {
                    return BadRequest(new
                    {
                        code = "401",
                        status = "Error",
                        message = "Username and password are required"
                    });
                }

                // 1. Get user from SAP B1 UDT
                var sapUser = await GetUserAsync(user.Username);

                // 2. Check username/password
                if (sapUser == null || sapUser.U_Password != user.Password)
                {
                    return Unauthorized(new
                    {
                        code = "402",
                        status = "Error",
                        message = "Invalid username or password"
                    });
                }

                // 3. Generate JWT
                var token = _tokenGenerater.GenerateToken(sapUser.Code, sapUser.Name, sapUser.U_Role);

                // 4. Return the same response format as before
                return Ok(new LoginResult
                {
                    code = "200",
                    token = token,
                    expiresInMinutes = _jwtSettings.ExpirationMinutes
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    userName = user?.Username,
                    status = "Error",
                    message = "Server error: " + ex.Message
                });
            }
        }
        private async Task<ApiUser?> GetUserAsync(string username)
        {
            var escapedUsername = username.Replace("'", "''");

            var url = $"/U_APIUSER?$filter=Code eq '{escapedUsername}' and U_Active eq 'Yes'";
            var response = await _sap.GetValueAsync(url);
            var users = JsonSerializer.Deserialize<List<ApiUser>>(response.GetRawText());

            return users?.FirstOrDefault();
        }
    }
}
