using RealProject.Entities;
using RealProject.Models;

namespace RealProject.Services
{
    public class AdminService : BaseService<Instructor>
    {
        public AdminService(AppDbContext context) : base(context) { }

        public int Login(UserLoginModel model)
        {
            model.Password = Utility.Security.QuickHash(model.Password);

            var user = _context.Admins.FirstOrDefault(c => c.PhoneNumber == model.PhoneNumber
                && c.Password == model.Password);

            if (user == null) return -1;

            return user.Id;
        }
    }
}
