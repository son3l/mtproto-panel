using Microsoft.Extensions.Configuration;
using mtproto_panel_domain.Dto;

namespace mtproto_panel_domain.Services
{
    public class AuthService
    {
        private readonly JwtService _jwt;
        private readonly LoginRequest _loginRequest;

        public AuthService(IConfiguration configuration, JwtService jwt)
        {
            _loginRequest = configuration.GetSection("AdminSettings").Get<LoginRequest>() ?? new LoginRequest { Username = "admin", Password = "admin" };
            _jwt = jwt;
        }

        public async Task<string> Login(string username, string password)
        {
            if (username != _loginRequest.Username || password != _loginRequest.Password)
                throw new Exception("Invalid credentials");

            return _jwt.GenerateToken(new Models.Panel.PanelUser { Username = _loginRequest.Username });
        }
    }
}
