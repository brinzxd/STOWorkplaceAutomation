using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace STOWorkplaceAutomation.Models
{
    /// <summary>
    /// Модель заявки от клиента
    /// </summary>
    [Table("Requests")]
    public class Request
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RequestId { get; set; }

        public int? ClientId { get; set; }

        [Required]
        [MaxLength(100)]
        public string ClientName { get; set; }

        [Required]
        [MaxLength(20)]
        public string ClientPhone { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } // New, Processed, Converted

        public int? ConvertedToOrderId { get; set; }

        // Навигационные свойства
        [ForeignKey("ClientId")]
        public virtual Client Client { get; set; }
    }
}
