using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealProject.Models
{
    public class UserRegisterModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        [StringLength(128, MinimumLength = 8)]
        public string Password { get; set; }
        public string RePassword { get; set; }
    }
}
