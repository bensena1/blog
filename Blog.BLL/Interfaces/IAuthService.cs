using Blog.DTO;
using Blog.Entity;
using System.Threading.Tasks;

// IAuthService.cs - Düzeltilmiş
using Blog.DTO;
using Blog.Entity;
using System.Threading.Tasks;

namespace Blog.BLL.Interfaces
{
    public interface IAuthService
    {
        Task<UserDto> RegisterAsync(UserRegisterDto registerDto);
        Task<User?> AuthenticateAsync(UserLoginDto loginDto);
        string CreateToken(User user);
    }
}