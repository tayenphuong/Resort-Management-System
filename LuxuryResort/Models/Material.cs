using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace LuxuryResort.Models
{
    public class Material
    {
        [Key]
        public int MaterialId { get; set; }

        [Required, StringLength(100)]
        public string MaterialName { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        [Required]
        public int QuantityInStock { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        public DateTime DateAdded { get; set; } = DateTime.Now;
    }
}

