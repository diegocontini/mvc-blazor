using System.ComponentModel.DataAnnotations;

namespace Mvc.Models
{
    public class User
    {
        public int Id { get; set; }
        
        [Required]
        public string Username { get; set; }
        
        [Required]
        public string Password { get; set; }
        
        [Required]
        public string Role { get; set; } // "Admin" or "Vendor"
        
        public bool IsActive { get; set; } = true;
    }
}
