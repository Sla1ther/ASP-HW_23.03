using WebApplication4.DTOs;
using WebApplication4.Models;
using System.Security.Cryptography;
using WebApplication4.Services.Interfaces;
using System.Text;
using Konscious.Security.Cryptography;
namespace WebApplication4.Services
{
    public class AuthServiceWithHash : IAuthService
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        private List<User> _users = new List<User>();
        private int id = 1;
        public void Register(RegisterDto registrDto)
        {
            if (_users.Any(u => u.Email == registrDto.Email))
                throw new InvalidOperationException("Email already registered.");
            var salt = GenerateSalt(16);
            _users.Add(new User
            {
                Id = id++,
                Email = registrDto.Email,
                salt = salt,
                PasswordHash = ReturnHashPassword(registrDto.Password, salt)
            });
        }
        public List<User> GetUsers()
        {
            return _users;
        }
        public bool Login(LoginDto loginDto)
        {
            var user = _users.FirstOrDefault(u => u.Email == loginDto.Email);
            if (user == null) return false;

            return VerifyPassword(loginDto.Password, user.salt, user.PasswordHash);
        }
        private string ReturnHashPassword(string pass, string salt)
        {
            byte[] saltBytes = Encoding.UTF8.GetBytes(salt);

            using (var kdf = new Rfc2898DeriveBytes(pass, saltBytes, 100_000, HashAlgorithmName.SHA256))
            {
                byte[] hash = kdf.GetBytes(32);
                return Convert.ToBase64String(hash);
            }

        }


        private byte[] ApplyArgon2(string data, string salt)
        {
            byte[] saltBytes = Encoding.UTF8.GetBytes(salt);
            byte[] dataBytes = Encoding.UTF8.GetBytes(data);

            var argon2 = new Argon2id(dataBytes)
            {
                Salt = saltBytes,
                DegreeOfParallelism = 8,
                Iterations = 4,
                MemorySize = 1024 * 64
            };
            return argon2.GetBytes(32);
        }
        private bool VerifyPassword(string enteredPassword, string salt, string storedHash)
        {
            string hashOfEnteredPassword = ReturnHashPassword(enteredPassword, salt);
            return hashOfEnteredPassword == storedHash;
        }
        private string GenerateSalt(int count_of_nums)
        {
            var random = new Random();
            var line = new StringBuilder();

            for (int i = 0; i < count_of_nums; i++)
                line.Append(chars[random.Next(chars.Length)]);

            return line.ToString();

        }

    }
}
