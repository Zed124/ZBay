using WebApplication1.DAL.Entities;
using WebApplication1.ViewModels;

namespace WebApplication1.Mappings
{
    public static class UserMapping
    {
        public static UserViewModel ToViewModel(this User user)
        {
            return new UserViewModel
            {
                ID = user.ID,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                MobileNo = user.MobileNo,
                Age = user.Age,
                Gender = user.Gender
            };
        }
        public static User ToEntity(this UserViewModel model)
        {
            return new User
            {
                ID = model.ID,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                MobileNo = model.MobileNo,
                Age = model.Age,
                Gender = model.Gender
            };
        }
    }
}