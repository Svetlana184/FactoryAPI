using System.Reflection.Metadata;
using Microsoft.EntityFrameworkCore;
using MyApp;

//Console.WriteLine("1 - список всех товаров \n2 - список всех пользователей \n3 - список всех заказов \n4 - список всех заказов определенного пользователя \n5 - список товаров в статусах");
//int number = int.Parse(Console.ReadLine());

PostgresContext db = new PostgresContext();


List<User> users = db.Users.Where(u => u.FirstName == "Иван").ToList();
var users1 = from u in db.Users where u.FirstName == "Ivan" select u.LastName;

foreach (User u in users)
{
    Console.WriteLine($"{u.IdUser} {u.FirstName} {u.LastName}");
}

User user = db.Users.FirstOrDefault(p => p.Login == "petr")!;
Console.WriteLine(user.LastName);

Console.WriteLine(db.Users.Contains(user));

Console.WriteLine(db.Users.Any(user => user.IdCompany != null));

Console.WriteLine(db.Users.Count());