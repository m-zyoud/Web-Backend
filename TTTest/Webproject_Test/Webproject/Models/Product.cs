using System.ComponentModel.DataAnnotations;

namespace Webproject.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public decimal? Price { get; set; }
        public string CountryOfOrigin { get; set; }
        public string Brand { get; set; }
        public string ImageUrl { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}