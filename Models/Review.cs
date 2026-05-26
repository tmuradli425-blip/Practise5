using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Practise4.Models
{
    public class Review: BaseEntity
    {
        [Required]
        [StringLength(30)]
        public string UserName { get; set; }
        [Required]
        [StringLength(50)]
        public string Comment { get; set; }
        public DateTime CreateData { get; set; } = DateTime.Now;
        public Product? Product { get; set; }
        public int ProductId { get; set; }
    }
}
