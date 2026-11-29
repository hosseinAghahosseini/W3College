using System.ComponentModel.DataAnnotations;

namespace RealProject.Entities
{
    public class Admin : Base
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string PhoneNumber { get; set; }


        [StringLength(128, MinimumLength = 8)]
        public string Password { get; set; }

        public string ImageUrl { get; set; } = "/images/admin.svg";
    }
}
