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
        public void Register(RegisterDto dto)
        {
            if (_users.Any(u => u.Email == dto.Email))
                throw new InvalidOperationException("Email already registered.");
            string salt = GenerateSalt(32);
            _users.Add(new User
            {
                Id = id++,
                Email = dto.Email,
                PasswordHash = ReturnHashPassword(dto.Password, salt),
                salt = salt,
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
        // my method
        private string ReturnHashPassword(string pass, string salt)
        {
            byte[] argon2Hash = ApplyArgon2(pass, salt);

            string argon2Base64 = Convert.ToBase64String(argon2Hash);
            string rotatedHash = RotateCharacterIndices(argon2Base64);

            byte[] rotatedBytes = Encoding.UTF8.GetBytes(rotatedHash);
            using (var sha256 = SHA256.Create())
            {
                byte[] finalHash = sha256.ComputeHash(rotatedBytes);
                return Convert.ToBase64String(finalHash);
            }
        }


        

        private string RotateCharacterIndices(string input)
        {
            var result = new StringBuilder();
            for (int i = 0; i < input.Length; i++)
            {
                char currentChar = input[i];
                int rotationShift = (i / 2) % 256;
                int charValue = (int)currentChar;
                int rotatedValue = ((charValue + rotationShift) % 256);
                result.Append((char)rotatedValue);
            }
            return result.ToString();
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

        private bool VerifyPassword(string pass, string salt, string hashed)
        {
            string tmpHash = ReturnHashPassword(pass, salt);
            return tmpHash == hashed;
        }

        private string MakeCodePass(string pass)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(pass));
        }


        private string GenerateSalt(int count_of_nums)
        {
            var line = new StringBuilder();

            for (int i = 0; i < count_of_nums; i++)
            {
                line.Append(chars[new Random().Next(chars.Length)]);
            }
            return line.ToString();

        }

    }
}
