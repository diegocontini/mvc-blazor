using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mvc.Models;

namespace Mvc.Services
{
    public class UserService
    {
        private readonly List<User> _users = new List<User>
        {
            new User 
            { 
                Id = 1, 
                Username = "admin", 
                Password = "admin123", 
                Role = "Admin", 
                IsActive = true 
            },
            new User 
            { 
                Id = 2, 
                Username = "vendor", 
                Password = "vendor123", 
                Role = "Vendor", 
                IsActive = true 
            }
        };

        public Task<User> AuthenticateAsync(string username, string password)
        {
            var user = _users.Find(u => 
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && 
                u.Password == password && 
                u.IsActive);
            
            return Task.FromResult(user);
        }

        public Task<List<User>> GetAllUsersAsync()
        {
            return Task.FromResult(_users);
        }

        public Task<User> GetUserByIdAsync(int id)
        {
            return Task.FromResult(_users.Find(u => u.Id == id));
        }
    }
}
