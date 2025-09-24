// PostService.cs - Düzeltilmiş
using Blog.BLL.Interfaces;
using Blog.DAL.Repositories;
using Blog.DTO;
using Blog.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Blog.BLL
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;
        private readonly IUserRepository _userRepository;

        public PostService(IPostRepository postRepository, IUserRepository userRepository)
        {
            _postRepository = postRepository;
            _userRepository = userRepository;
        }

        public async Task<List<PostDto>> GetAllPostsAsync()
        {
            var posts = await _postRepository.GetAllAsync();

            return posts.Select(p => new PostDto
            {
                Id = p.Id,
                Title = p.Title,
                Content = p.Content,
                CreatedAt = p.CreatedAt,
                UserId = p.UserId,
                UserName = p.User.UserName
            }).ToList();
        }

        public async Task<PostDto?> GetPostByIdAsync(int id)
        {
            var post = await _postRepository.GetByIdAsync(id);
            if (post == null)
                return null;

            return new PostDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                CreatedAt = post.CreatedAt,
                UserId = post.UserId,
                UserName = post.User.UserName
            };
        }

        public async Task<PostDto> CreatePostAsync(PostCreateDto dto)
        {
            // Kullanıcının varlığını kontrol et
            var user = await _userRepository.GetByIdAsync(dto.UserId);
            if (user == null)
                throw new InvalidOperationException("Kullanıcı bulunamadı.");

            var post = new Post
            {
                Title = dto.Title,
                Content = dto.Content,
                CreatedAt = DateTime.Now,
                UserId = dto.UserId // DTO'dan UserId'yi kullan
            };

            await _postRepository.AddAsync(post);

            return new PostDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                CreatedAt = post.CreatedAt,
                UserId = post.UserId,
                UserName = user.UserName
            };
        }

        public async Task UpdatePostAsync(int id, PostCreateDto dto)
        {
            var post = await _postRepository.GetByIdAsync(id);
            if (post == null)
                throw new InvalidOperationException("Post bulunamadı.");

            post.Title = dto.Title;
            post.Content = dto.Content;

            await _postRepository.UpdateAsync(post);
        }

        public async Task DeletePostAsync(int id)
        {
            var post = await _postRepository.GetByIdAsync(id);
            if (post == null)
                throw new InvalidOperationException("Post bulunamadı.");

            await _postRepository.DeleteAsync(id);
        }

        public async Task<List<PostDto>> GetPostsByUserIdAsync(int userId)
        {
            var posts = await _postRepository.GetPostsByUserIdAsync(userId);

            return posts.Select(p => new PostDto
            {
                Id = p.Id,
                Title = p.Title,
                Content = p.Content,
                CreatedAt = p.CreatedAt,
                UserId = p.UserId,
                UserName = p.User.UserName
            }).ToList();
        }
    }
}