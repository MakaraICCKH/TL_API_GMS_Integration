namespace CoreWebAPI.Model
{
    public class ApiUser
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string U_Password { get; set; } = string.Empty;
        public string U_PasswordHash { get; set; } = string.Empty;
        public string U_Role { get; set; } = string.Empty;
        public string U_Active { get; set; } = string.Empty;
    }

    public class Users
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public int? UserId { get; set; }
    }
    public class Login
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
    public class LoginResult
    {
        public string code { get; set; }
        public string token { get; set; }
        public int expiresInMinutes { get; set; }
    }
}
