using alis.Data;
using alis.Helpers;
using alis.Models;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;

namespace alis.Application.Services
{
    public class AccService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public AccService(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<(bool Success, string Message, string? Token)> LoginAsync(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return (false, "Пользователь не найден", null);

            var hashed = PasswordHasher.Hash(password);
            if (user.Password != hashed)
                return (false, "Неверный пароль", null);

            var jwtKey = _config["supersecretkey"];
            var token = JwtTokenService.GenerateToken(user.Email, jwtKey);

            return (true, "Успешный вход", token);
        }

        public async Task<User?> GetAsync(Guid id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<(bool Success, string Message, User? User)> UpdateAsync(Guid id, string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
                return (false, "Пользователь не найден", null);

            if (!IsEmail(email))
                return (false, "Неверный email", null);

            user.Email = email;
            await _context.SaveChangesAsync();

            return (true, "Email обновлен", user);
        }

        public async Task<(bool Success, string Message, User? User)> RegisterAsync(User user)
        {
            if (!IsEmail(user.Email))
                return (false, "Неверный email", null);

            var exists = await _context.Users.AnyAsync(u => u.Email == user.Email);
            if (exists)
                return (false, "Email уже используется", null);

            if (string.IsNullOrWhiteSpace(user.Password) || user.Password.Length < 6)
                return (false, "Пароль должен быть не менее 6 символов", null);

            user.Id = Guid.NewGuid();
            user.Password = PasswordHasher.Hash(user.Password);

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return (true, "Регистрация успешна", user);
        }

        private static bool IsEmail(string input)
        {
            try
            {
                var addr = new MailAddress(input);
                return addr.Address == input;
            }
            catch
            {
                return false;
            }
        }
    }
}