using System.ComponentModel.DataAnnotations;

namespace RealProject.Entities
{
    public class Instructor : Base
    {
        public string Name { get; set; } = "استاد عمره";
        public string? Email { get; set; }
        public string? About { get; set; }
        public string ImageUrl { get; set; } = "/images/ostad_omreh.svg";

        public string? PhoneNumber { get; set; }

        [StringLength(128, MinimumLength = 8)]
        public string? Password { get; set; }

        public List<Course> Courses { get; set; }
    }
}
