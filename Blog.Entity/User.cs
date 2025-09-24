using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// User.cs - Düzeltilmiş
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Blog.Entity
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Role { get; set; } = "User";

        // Navigation property
        public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}