// AuthService.cs - Düzeltilmiş (BCrypt ile şifreleme)
using Blog.BLL.Interfaces;
using Blog.DAL.Repositories;
using Blog.DTO;
using Blog.Entity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;

namespace Blog.BLL
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<UserDto> RegisterAsync(UserRegisterDto registerDto)
        {
            // Kullanıcı var mı kontrol et
            if (await _userRepository.UserExistsAsync(registerDto.UserName))
            {
                throw new InvalidOperationException("Bu kullanıcı adı zaten kullanılıyor.");
            }

            var user = new User
            {
                UserName = registerDto.UserName,
                Password = BCrypt.Net.BCrypt.HashPassword(registerDto.Password), // Şifreyi hashle
                Role = registerDto.Role
            };

            var createdUser = await _userRepository.AddUserAsync(user);

            return new UserDto
            {
                Id = createdUser.Id,
                UserName = createdUser.UserName,
                Role = createdUser.Role
            };
        }

        public async Task<User?> AuthenticateAsync(UserLoginDto loginDto)
        {
            var user = await _userRepository.GetByUsernameAsync(loginDto.UserName);

            if (user != null && BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password))
            {
                return user;
            }

            return null;
        }

        public string CreateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserId", user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
