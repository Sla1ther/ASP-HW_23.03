using WebApplication4.DTOs;
using WebApplication4.Models;
using WebApplication4.Services.Interfaces;

namespace WebApplication4.Services
{
    public class AuthServiceWithoutHash : IAuthService
    {
        List<User> users = new List<User>();
        int id = 1;

        public void Register(RegisterDto registrDto)
        {
            var user = new User
            {
                Id = id++,
                Username = registrDto.Email,
                Password = registrDto.Password
            };
            users.Add(user);
        }

        public List<User> GetUsers()
        {
            return users;
        }

        public bool Login(LoginDto loginDto)
        {
            var user = users.FirstOrDefault(u => u.Username == loginDto.Email && u.Password == loginDto.Password);
            return user != null;
        }
    }
}