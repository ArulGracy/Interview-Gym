
using ProIdentity.Application.DTOs.Auth;

namespace ProIdentity.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<string> Login(LoginDto dto);

        Task Register(RegisterDto dto);
    }
}
