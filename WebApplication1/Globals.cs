using WebApplication1.Models;

namespace WebApplication1
{
    public static class Globals
    {
        public static List<UserModel> Users = new List<UserModel>
        {
            new UserModel
            {
                ID = 1,
                FirstName  = "John",
                LastName   = "Doe",
                Email      = "JohnDoe@gmail.com",
                MobileNo   = 0789123456,
                Age        = 30,
                Gender     =  "Male",
            },
            new UserModel
{
    ID = 2,
    FirstName  = "Sarah",
    LastName   = "Ali",
    Email      = "sarah.ali@gmail.com",
    MobileNo   = 0791234567,
    Age        = 25,
    Gender     = "Female",
},

new UserModel
{
    ID = 3,
    FirstName  = "Michael",
    LastName   = "Smith",
    Email      = "michael.smith@gmail.com",
    MobileNo   = 0782233445,
    Age        = 35,
    Gender     = "Male",
},

new UserModel
{
    ID = 4,
    FirstName  = "Lina",
    LastName   = "Haddad",
    Email      = "lina.haddad@gmail.com",
    MobileNo   = 0779988776,
    Age        = 28,
    Gender     = "Female",
},

new UserModel
{
    ID = 5,
    FirstName  = "Omar",
    LastName   = "Khaled",
    Email      = "omar.khaled@gmail.com",
    MobileNo   = 0798877665,
    Age        = 32,
    Gender     = "Male",
},

new UserModel
{
    ID = 6,
    FirstName  = "Emily",
    LastName   = "Johnson",
    Email      = "emily.johnson@gmail.com",
    MobileNo   = 0785566778,
    Age        = 22,
    Gender     = "Female",
},

new UserModel
{
    ID = 7,
    FirstName  = "Ahmad",
    LastName   = "Yousef",
    Email      = "ahmad.yousef@gmail.com",
    MobileNo   = 0793344556,
    Age        = 27,
    Gender     = "Male",
},

new UserModel
{
    ID = 8,
    FirstName  = "Noor",
    LastName   = "Salem",
    Email      = "noor.salem@gmail.com",
    MobileNo   = 0776655443,
    Age        = 24,
    Gender     = "Female",
},

new UserModel
{
    ID = 9,
    FirstName  = "David",
    LastName   = "Brown",
    Email      = "david.brown@gmail.com",
    MobileNo   = 0781122334,
    Age        = 40,
    Gender     = "Male",
},

new UserModel
{
    ID = 10,
    FirstName  = "Yara",
    LastName   = "Nasser",
    Email      = "yara.nasser@gmail.com",
    MobileNo   = 0794433221,
    Age        = 26,
    Gender     = "Female",
},

new UserModel
{
    ID = 11,
    FirstName  = "Hassan",
    LastName   = "Abdullah",
    Email      = "hassan.abdullah@gmail.com",
    MobileNo   = 0786677889,
    Age        = 31,
    Gender     = "Male",
},

new UserModel
{
    ID = 12,
    FirstName  = "Maya",
    LastName   = "Farah",
    Email      = "maya.farah@gmail.com",
    MobileNo   = 0775544332,
    Age        = 29,
    Gender     = "Female",
},

new UserModel
{
    ID = 13,
    FirstName  = "James",
    LastName   = "Wilson",
    Email      = "james.wilson@gmail.com",
    MobileNo   = 0799988112,
    Age        = 38,
    Gender     = "Male",
},

new UserModel
{
    ID = 14,
    FirstName  = "Rana",
    LastName   = "Tariq",
    Email      = "rana.tariq@gmail.com",
    MobileNo   = 0784455667,
    Age        = 23,
    Gender     = "Female",
},

new UserModel
{
    ID = 15,
    FirstName  = "Khalil",
    LastName   = "Saeed",
    Email      = "khalil.saeed@gmail.com",
    MobileNo   = 0792211334,
    Age        = 34,
    Gender     = "Male",
},

new UserModel
{
    ID = 16,
    FirstName  = "Diana",
    LastName   = "George",
    Email      = "diana.george@gmail.com",
    MobileNo   = 0778899001,
    Age        = 27,
    Gender     = "Female",
},
        };
        public static List<EmployeeModel> Employees = new List<EmployeeModel>
        {
            new EmployeeModel
{
    ID = 1,
    FirstName = "Ahmad",
    LastName = "Saleh",
    DateHired = new DateTime(2022, 5, 10),
    Position = "Manager"
},

new EmployeeModel
{
    ID = 2,
    FirstName = "Lina",
    LastName = "Hassan",
    DateHired = new DateTime(2023, 3, 15),
    Position = "Cashier"
},

new EmployeeModel
{
    ID = 3,
    FirstName = "Omar",
    LastName = "Khaled",
    DateHired = new DateTime(2021, 7, 20),
    Position = "Supervisor"
},

new EmployeeModel
{
    ID = 4,
    FirstName = "Sara",
    LastName = "Ali",
    DateHired = new DateTime(2024, 1, 5),
    Position = "HR"
},

new EmployeeModel
{
    ID = 5,
    FirstName = "Yousef",
    LastName = "Nasser",
    DateHired = new DateTime(2022, 11, 11),
    Position = "Accountant"
},

new EmployeeModel
{
    ID = 6,
    FirstName = "Maya",
    LastName = "Farah",
    DateHired = new DateTime(2023, 6, 18),
    Position = "Receptionist"
},

new EmployeeModel
{
    ID = 7,
    FirstName = "Khalil",
    LastName = "Saeed",
    DateHired = new DateTime(2020, 9, 25),
    Position = "Security"
},

new EmployeeModel
{
    ID = 8,
    FirstName = "Rana",
    LastName = "Tariq",
    DateHired = new DateTime(2024, 2, 1),
    Position = "Assistant"
},

new EmployeeModel
{
    ID = 9,
    FirstName = "Hassan",
    LastName = "Abdullah",
    DateHired = new DateTime(2021, 4, 30),
    Position = "IT Support"
},

new EmployeeModel
{
    ID = 10,
    FirstName = "Noor",
    LastName = "Salem",
    DateHired = new DateTime(2023, 8, 12),
    Position = "Marketing"
},

new EmployeeModel
{
    ID = 11,
    FirstName = "Zaid",
    LastName = "Yousef",
    DateHired = new DateTime(2022, 10, 3),
    Position = "Sales"
},

new EmployeeModel
{
    ID = 12,
    FirstName = "Diana",
    LastName = "George",
    DateHired = new DateTime(2021, 12, 22),
    Position = "Designer"
},

new EmployeeModel
{
    ID = 13,
    FirstName = "Fadi",
    LastName = "Haddad",
    DateHired = new DateTime(2020, 6, 14),
    Position = "Engineer"
},

new EmployeeModel
{
    ID = 14,
    FirstName = "Yara",
    LastName = "Nasser",
    DateHired = new DateTime(2024, 3, 9),
    Position = "Intern"
},

new EmployeeModel
{
    ID = 15,
    FirstName = "Tariq",
    LastName = "Mahmoud",
    DateHired = new DateTime(2022, 7, 7),
    Position = "Warehouse"
},
        };

        public static List<ProductModel> Products = new List<ProductModel> 
        {
            new ProductModel
{
    ID = 1,
    ProductName = "Milk",
    ProductType = "Dairy",
    Quantity = 50,
    ProductionDate = new DateTime(2026, 3, 1),
    ExpirationDate = new DateTime(2026, 3, 10)
},

new ProductModel
{
    ID = 2,
    ProductName = "Bread",
    ProductType = "Bakery",
    Quantity = 100,
    ProductionDate = new DateTime(2026, 4, 1),
    ExpirationDate = new DateTime(2026, 4, 5)
},

new ProductModel
{
    ID = 3,
    ProductName = "Cheese",
    ProductType = "Dairy",
    Quantity = 40,
    ProductionDate = new DateTime(2026, 2, 15),
    ExpirationDate = new DateTime(2026, 5, 15)
},

new ProductModel
{
    ID = 4,
    ProductName = "Chicken Breast",
    ProductType = "Meat",
    Quantity = 60,
    ProductionDate = new DateTime(2026, 4, 10),
    ExpirationDate = new DateTime(2026, 4, 17)
},

new ProductModel
{
    ID = 5,
    ProductName = "Orange Juice",
    ProductType = "Beverage",
    Quantity = 80,
    ProductionDate = new DateTime(2026, 3, 20),
    ExpirationDate = new DateTime(2026, 4, 20)
},

new ProductModel
{
    ID = 6,
    ProductName = "Yogurt",
    ProductType = "Dairy",
    Quantity = 70,
    ProductionDate = new DateTime(2026, 4, 5),
    ExpirationDate = new DateTime(2026, 4, 15)
},

new ProductModel
{
    ID = 7,
    ProductName = "Rice",
    ProductType = "Grains",
    Quantity = 200,
    ProductionDate = new DateTime(2025, 12, 1),
    ExpirationDate = new DateTime(2027, 12, 1)
},

new ProductModel
{
    ID = 8,
    ProductName = "Pasta",
    ProductType = "Grains",
    Quantity = 150,
    ProductionDate = new DateTime(2025, 11, 10),
    ExpirationDate = new DateTime(2027, 11, 10)
},

new ProductModel
{
    ID = 9,
    ProductName = "Butter",
    ProductType = "Dairy",
    Quantity = 30,
    ProductionDate = new DateTime(2026, 3, 25),
    ExpirationDate = new DateTime(2026, 6, 25)
},

new ProductModel
{
    ID = 10,
    ProductName = "Apples",
    ProductType = "Fruits",
    Quantity = 120,
    ProductionDate = new DateTime(2026, 4, 1),
    ExpirationDate = new DateTime(2026, 4, 20)
},

new ProductModel
{
    ID = 11,
    ProductName = "Bananas",
    ProductType = "Fruits",
    Quantity = 90,
    ProductionDate = new DateTime(2026, 4, 2),
    ExpirationDate = new DateTime(2026, 4, 10)
},

new ProductModel
{
    ID = 12,
    ProductName = "Eggs",
    ProductType = "Dairy",
    Quantity = 180,
    ProductionDate = new DateTime(2026, 4, 5),
    ExpirationDate = new DateTime(2026, 5, 5)
},

new ProductModel
{
    ID = 13,
    ProductName = "Tomato Sauce",
    ProductType = "Canned",
    Quantity = 75,
    ProductionDate = new DateTime(2025, 10, 1),
    ExpirationDate = new DateTime(2027, 10, 1)
},

new ProductModel
{
    ID = 14,
    ProductName = "Cereal",
    ProductType = "Breakfast",
    Quantity = 110,
    ProductionDate = new DateTime(2025, 12, 15),
    ExpirationDate = new DateTime(2026, 12, 15)
},

new ProductModel
{
    ID = 15,
    ProductName = "Frozen Pizza",
    ProductType = "Frozen",
    Quantity = 45,
    ProductionDate = new DateTime(2026, 2, 20),
    ExpirationDate = new DateTime(2026, 8, 20)
},
        };
    }
}
