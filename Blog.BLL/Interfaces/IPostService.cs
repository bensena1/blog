// IPostService.cs - GetPostsByUserIdAsync eklendi
using Blog.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Blog.BLL.Interfaces
{
    public interface IPostService
    {
        Task<List<PostDto>> GetAllPostsAsync();
        Task<PostDto?> GetPostByIdAsync(int id);
        Task<PostDto> CreatePostAsync(PostCreateDto dto);
        Task UpdatePostAsync(int id, PostCreateDto dto);
        Task DeletePostAsync(int id);
        Task<List<PostDto>> GetPostsByUserIdAsync(int userId);
    }
}