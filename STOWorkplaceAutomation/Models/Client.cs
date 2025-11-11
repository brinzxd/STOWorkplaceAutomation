using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Controls;

namespace STOWorkplaceAutomation.Models
{
    /// <summary>
    /// Модель клиента СТО
    /// </summary>
    [Table("Clients")]
    public class Client
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ClientId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(100)]
        public string Email { get; set; }

        [MaxLength(200)]
        public string Address { get; set; }

        [MaxLength(50)]
        public string CarBrand { get; set; }

        [MaxLength(50)]
        public string CarModel { get; set; }

        [MaxLength(20)]
        public string CarNumber { get; set; }

        [MaxLength(20)]
        public string VIN { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        // Навигационное свойство
        public virtual ICollection<Order> Orders { get; set; }
    }
}
