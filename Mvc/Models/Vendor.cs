using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Mvc.Models
{
    public class Vendor
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        public string ContactInfo { get; set; }
        
        public int UserId { get; set; }
        
        public User User { get; set; }
        
        public List<Order> Orders { get; set; } = new List<Order>();
        
        public List<VendorCommission> Commissions { get; set; } = new List<VendorCommission>();
    }
}
