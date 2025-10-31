using System;
using System.ComponentModel.DataAnnotations;

namespace Mvc.Models
{
    public class Order
    {
        public int Id { get; set; }
        
        public int VehicleId { get; set; }
        
        public Vehicle Vehicle { get; set; }
        
        public int VendorId { get; set; }
        
        public Vendor Vendor { get; set; }
        
        [Required]
        public decimal SalePrice { get; set; }
        
        [Required]
        public DateTime SaleDate { get; set; }
        
        public string CustomerName { get; set; }
        
        public string CustomerContact { get; set; }
        
        public string Status { get; set; } // Pending, Completed, Cancelled
    }
}
