using System.ComponentModel.DataAnnotations;

namespace Mvc.Models
{
    public class CommissionTable
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Required]
        public decimal BaseRate { get; set; } // Base commission percentage
        
        public decimal BonusThreshold { get; set; } // Sales amount that triggers bonus
        
        public decimal BonusRate { get; set; } // Additional percentage when threshold is met
        
        public bool IsActive { get; set; } = true;
    }
}
