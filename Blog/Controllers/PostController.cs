// PostController.cs - Düzeltilmiş
using Blog.BLL.Interfaces;
using Blog.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Blog.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpGet]
        [AllowAnonymous] // Herkese açık
        public async Task<ActionResult<List<PostDto>>> GetAll()
        {
            try
            {
                var posts = await _postService.GetAllPostsAsync();
                return Ok(posts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Postlar alınırken hata oluştu", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [AllowAnonymous] // Herkese açık
        public async Task<ActionResult<PostDto>> GetById(int id)
        {
            try
            {
                var post = await _postService.GetPostByIdAsync(id);
                if (post == null)
                    return NotFound(new { message = "Post bulunamadı" });

                return Ok(post);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Post alınırken hata oluştu", error = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<ActionResult<List<PostDto>>> GetByUserId(int userId)
        {
            try
            {
                var posts = await _postService.GetPostsByUserIdAsync(userId);
                return Ok(posts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Kullanıcı postları alınırken hata oluştu", error = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult<PostDto>> Create(PostCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userIdClaim = User.FindFirst("UserId")?.Value;
                if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
                    return Unauthorized(new { message = "Geçersiz kullanıcı bilgisi" });

                dto.UserId = userId;

                var createdPost = await _postService.CreatePostAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = createdPost.Id }, createdPost);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Post oluşturulurken hata oluştu", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult> Update(int id, PostCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userIdClaim = User.FindFirst("UserId")?.Value;
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

                if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
                    return Unauthorized(new { message = "Geçersiz kullanıcı bilgisi" });

                var existingPost = await _postService.GetPostByIdAsync(id);
                if (existingPost == null)
                    return NotFound(new { message = "Post bulunamadı" });

                // Admin veya post sahibi değilse işlem yasaklı
                if (userRole != "Admin" && existingPost.UserId != userId)
                    return Forbid();

                await _postService.UpdatePostAsync(id, dto);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Post güncellenirken hata oluştu", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var userIdClaim = User.FindFirst("UserId")?.Value;
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

                if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
                    return Unauthorized(new { message = "Geçersiz kullanıcı bilgisi" });

                var existingPost = await _postService.GetPostByIdAsync(id);
                if (existingPost == null)
                    return NotFound(new { message = "Post bulunamadı" });

                // Admin veya post sahibi değilse işlem yasaklı
                if (userRole != "Admin" && existingPost.UserId != userId)
                    return Forbid();

                await _postService.DeletePostAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Post silinirken hata oluştu", error = ex.Message });
            }
        }
    }
}