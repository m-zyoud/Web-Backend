using System.ComponentModel.DataAnnotations;

namespace Webproject.Models
{
    public class User
    {
        public int UserId { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }

        public List<Product>? Products { get; set; }
    }
}