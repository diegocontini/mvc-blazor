using System;
using System.ComponentModel.DataAnnotations;

namespace Mvc.Models
{
    public class VendorCommission
    {
        public int Id { get; set; }
        
        public int OrderId { get; set; }
        
        public Order Order { get; set; }
        
        public int VendorId { get; set; }
        
        public Vendor Vendor { get; set; }
        
        public int CommissionTableId { get; set; }
        
        public CommissionTable CommissionTable { get; set; }
        
        [Required]
        public decimal Amount { get; set; }
        
        [Required]
        public DateTime CalculationDate { get; set; }
        
        public string Status { get; set; } // Pending, Paid, Cancelled
    }
}
