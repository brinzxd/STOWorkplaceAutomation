using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace STOWorkplaceAutomation.Models
{
    /// <summary>
    /// Связующая модель между заказом и запчастью
    /// </summary>
    [Table("OrderParts")]
    public class OrderPart
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderPartId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int PartId { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        // Навигационные свойства
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("PartId")]
        public virtual Part Part { get; set; }
    }
}
