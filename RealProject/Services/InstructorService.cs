using RealProject.Entities;
using RealProject.Models;

namespace RealProject.Services
{
    public class InstructorService : BaseService<Instructor>
    {
        public InstructorService(AppDbContext context) : base(context) { }

        public int Login(UserLoginModel model)
        {
            model.Password = Utility.Security.QuickHash(model.Password);

            var user = _context.Instructors.FirstOrDefault(c => c.PhoneNumber == model.PhoneNumber
                && c.Password == model.Password);

            if (user == null) return -1;

            return user.Id;
        }
    }
}
