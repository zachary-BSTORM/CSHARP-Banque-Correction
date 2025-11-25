using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SConnstructeurDemo
{
    public class User : IDisposable
    {
        protected int Id { get; set; }

        protected string Name { get; set; }

        protected string FirstName { get; set; }

        protected string Email { get; set; }

        protected string Password { get; set; }


        public User(int id,string name , string firstname)
        {
            this.Id = id;
            this.Name = name;
            this.FirstName = firstname;
        }

        public User(int id, string name, string firstname,string email , string password)
        {
            this.Id = id;
            this.Name = name;
            this.FirstName = firstname;
            this.Email = email;

        }


        public void AfficherInfo()
        {
            int id = 5;
            string texte = "Bonjour";
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            
            Dispose();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
