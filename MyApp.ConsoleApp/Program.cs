using MyApp.Application.Services;
using MyApp.Domain.Entities;

UserService userService = new UserService();

User u1 = new User();
u1.Id = 1;
u1.FirstName = "Alisher";
u1.LastName = "Karimov";
u1.Address = "Dushanbe";

User u2 = new User();
u2.Id = 2;
u2.FirstName = "Madina";
u2.LastName = "Rahimova";
u2.Address = "Khujand";

User u3 = new User();
u3.Id = 3;
u3.FirstName = "Siyovush";
u3.LastName = "Hasanov";
u3.Address = "Bokhtar";

User u4 = new User();
u4.Id = 4;
u4.FirstName = "Zarina";
u4.LastName = "Mirzoeva";
u4.Address = "Kulob";

userService.CreateUser(u1);
userService.CreateUser(u2);
userService.CreateUser(u3);
userService.CreateUser(u4);

foreach (var item in userService.GetUsers())
{
    Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Address}");
}

Console.WriteLine("-------------------");

userService.UpdateUser(2, "Madina", "Valieva", "Dushanbe");
userService.DeleteUser(3);

foreach (var item in userService.GetUsers())
{
    Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Address}");
}