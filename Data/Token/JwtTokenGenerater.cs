using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CoreWebAPI.Data.Token
{
    public class JwtTokenGenerater
    {
        private readonly JwtSettings _setting;

        public JwtTokenGenerater(JwtSettings settings)
        {
            _setting = settings;
        }

        public string GenerateToken(string code, string name, string role)
        {
            // Define user claims
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, code),
                new Claim("Username", name),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_setting.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _setting.Issuer,
                audience: _setting.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_setting.ExpirationMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
