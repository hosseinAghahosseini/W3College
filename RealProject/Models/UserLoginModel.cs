using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealProject.Models
{
    public class UserLoginModel
    {
        public string PhoneNumber { get; set; }
        [StringLength(128, MinimumLength = 8)]
        public string Password { get; set; }
        public string Role { get; set; } = "User";
    }
}
