
using ProIdentity.Application.DTOs.Auth;
using ProIdentity.Application.Interfaces.Services;

namespace ProIdentity.Application.Services
{
    public class AuthService : IAuthService
    {
        public async Task<string> Login(LoginDto dto)
        {
            // Dummy logic (replace with DB + JWT later)
            if (dto.Email == "admin@test.com" && dto.Password == "1234")
            {
                return "JWT-TOKEN";
            }

            throw new Exception("Invalid credentials");
        }

        public async Task Register(RegisterDto dto)
        {
            // Save user logic later
            await Task.CompletedTask;
        }
    }
}
