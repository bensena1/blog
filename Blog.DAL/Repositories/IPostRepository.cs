using Blog.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

// IPostRepository.cs - GetPostsByUserIdAsync eklendi
using Blog.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Blog.DAL.Repositories
{
    public interface IPostRepository
    {
        Task<List<Post>> GetAllAsync();
        Task<Post?> GetByIdAsync(int id);
        Task AddAsync(Post post);
        Task UpdateAsync(Post post);
        Task DeleteAsync(int id);
        Task<List<Post>> GetPostsByUserIdAsync(int userId);
    }
}