using System;

namespace JollibeeApp.Models
{
    public class User
    {
        public string Uid { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "customer"; // "customer" or "rider"
        public string ProfileImage { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
    }
}
