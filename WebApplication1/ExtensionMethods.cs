using DAL.Entities;
using WebApplication1.ViewModels;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WebApplication1
{
    public static class ExtensionMethods
    {
        #region Employee...

        public static EmployeeViewModel ToModel(this Employee source)
        {
            var target = new EmployeeViewModel
            {
                ID = source.ID,
                FirstName = source.FirstName,
                LastName = source.LastName,
                DateHired = source.DateHired,
                Position = source.Position
            };
            return target;
        }

        public static Employee ToEntity(this EmployeeViewModel source)
        {
            var target = new Employee
            {
                ID = source.ID,
                FirstName = source.FirstName,
                LastName = source.LastName,
                DateHired = source.DateHired,
                Position = source.Position
            };
            return target;
        }

        public static List<EmployeeViewModel> AsModels(this IQueryable<Employee> source)
        {
            List <EmployeeViewModel> newModels = new List<EmployeeViewModel>();
            foreach (Employee item in source)
            {
                EmployeeViewModel x = item.ToModel();
                newModels.Add(x);
            }
            return newModels;

            /* translates to 
            return source.Select(a => a.ToViewModel()).ToList();
             */
        }

        #endregion

        #region Product...

        public static ProductViewModel ToModel(this Product source)
        {
            var target = new ProductViewModel
            {
                ID = source.ID,
                ProductName = source.ProductName,
                ProductType = source.ProductType,
                Quantity = source.Quantity,
                ProductionDate = source.ProductionDate,
                ExpirationDate = source.ExpirationDate
            };

            return target;
        }

        public static Product ToEntity(this ProductViewModel source)
        {
            var target = new Product
            {
                ID = source.ID,
                ProductName = source.ProductName,
                ProductType = source.ProductType,
                Quantity = source.Quantity,
                ProductionDate = source.ProductionDate,
                ExpirationDate = source.ExpirationDate
            };

            return target;
        }

        public static void UpdateFromModel(this Product source, ProductViewModel arget)
        {
            source.ProductName = arget.ProductName;
            source.ProductType = arget.ProductType;
            source.Quantity = arget.Quantity;
            source.ProductionDate = arget.ProductionDate;
            source.ExpirationDate = arget.ExpirationDate;
            source.ProductCategoryId = arget.ProductCategoryId;
        }
        
        #endregion

        #region User...

        public static UserViewModel ToViewModel(this User source)
        {
            var target = new UserViewModel
            {
                ID = source.ID,
                FirstName = source.FirstName,
                LastName = source.LastName,
                Email = source.Email,
                MobileNo = source.MobileNo,
                Age = source.Age,
                Gender = source.Gender
            };

            return target;
        }

        public static User ToEntity(this UserViewModel source)
        {
            var target =  new User
            {
                ID = source.ID,
                FirstName = source.FirstName,
                LastName = source.LastName,
                Email = source.Email,
                MobileNo = source.MobileNo,
                Age = source.Age,
                Gender = source.Gender
            };
            return target;
        }

        #endregion

        #region ProductCategory...

        public static ProductCategoryViewModel ToModel(this ProductCategory source)
        {
            var target = new ProductCategoryViewModel
            {
                ID = source.ID,
                CategoryName = source.CategoryName
            };
            return target;
        }

        public static ProductCategory ToEntity(this ProductCategoryViewModel source)
        {
            var target = new ProductCategory
            {
                ID = source.ID,
                CategoryName = source.CategoryName
            };
            return target;
        }

        public static void UpdateFromModel(this ProductCategory product, ProductCategoryViewModel model)
        {
            product.CategoryName = model.CategoryName;
        }

        #endregion

    }
}