
using SConnstructeurDemo;
using System.Collections.Generic;
using M = System.Math;


User user = new(1,"Doe" , "John");

User user2 = new User(1,"Doe" , "John","email@mail.com", "test1234");

//user.id = 1;
//user.Name = "Doe";
//user.FirstName = "John";
//user.Email = "";
//user.Password = "1234";

Product p = new Product()
{
    Id = 1,
    Name = "Product 1",
    Price = 10.5,
    Rating = 5
};

Admin admin = new Admin(1,"Doe","Jane");

user.AfficherInfo();

//List users = new List();

using(StreamReader sr = new StreamReader("test.txt"))
{
    string line = sr.ReadLine();
    Console.WriteLine(line);
}
