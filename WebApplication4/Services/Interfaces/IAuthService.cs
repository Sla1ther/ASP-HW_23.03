using WebApplication4.DTOs;
using WebApplication4.Models;

namespace WebApplication4.Services.Interfaces
{
    public interface IAuthService
    {
        void Register(RegisterDto registerDto);
        List<User> GetUsers();
        bool Login(LoginDto loginDto);
    }
}
