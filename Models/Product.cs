using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practise4.Models
{
    public class Product:BaseEntity
    {
        [Required]
        [StringLength(30)]
        public string Name { get; set; }
        public decimal Price { get; set; }
        [Required]
        [StringLength(50)]
        public string Description { get; set; }
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }
        [ValidateNever]
        public ICollection<Review> Reviews { get; set; }
    }
}
