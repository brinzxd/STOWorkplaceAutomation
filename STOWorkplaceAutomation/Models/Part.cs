using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace STOWorkplaceAutomation.Models
{
    /// <summary>
    /// Модель запчасти
    /// </summary>
    [Table("Parts")]
    public class Part
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PartId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(100)]
        public string ArticleNumber { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [MaxLength(50)]
        public string Category { get; set; }

        [MaxLength(100)]
        public string Manufacturer { get; set; }

        public int Quantity { get; set; }

        public bool IsAvailable { get; set; } = true;

        // Навигационное свойство
        public virtual ICollection<OrderPart> OrderParts { get; set; }
    }
}
