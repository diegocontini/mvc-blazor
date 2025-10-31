using System.ComponentModel.DataAnnotations;
using System;
namespace Mvc.Models
{
    public class VehicleImage
    {
        public int Id { get; set; }
        
        public int VehicleId { get; set; }
        
        [Required]
        public string ImageUrl { get; set; }
        
        public bool IsMainImage { get; set; }
        
        public Vehicle Vehicle { get; set; }
    }
}


namespace Mvc.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        
        [Required]
        public string Make { get; set; }
        
        [Required]
        public string Model { get; set; }
        
        [Required]
        public int Year { get; set; }
        
        [Required]
        public decimal Price { get; set; }
        
        public string Description { get; set; }
        
        public string Status { get; set; } // Available, Sold, etc.
        
        public List<VehicleImage> Images { get; set; } = new List<VehicleImage>();
    }
}
