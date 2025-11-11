using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace STOWorkplaceAutomation.Models
{
    /// <summary>
    /// Связующая модель между заказом и услугой
    /// </summary>
    [Table("OrderServices")]
    public class OrderService
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderServiceId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int ServiceId { get; set; }

        public int Quantity { get; set; } = 1;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        // Навигационные свойства
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("ServiceId")]
        public virtual Service Service { get; set; }
    }
}
