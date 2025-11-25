using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SConnstructeurDemo
{
    internal class Admin : User
    {

        public string Acces { get; set; }

        //public Admin(int id,string name ,string firstname) : base(id,name,firstname )
        //{
        //    this.Acces = "Admin";
        //}

        public Admin(int id, string name, string firstname) : base(id, name, firstname)
        {
            this.Acces = "Admin";
        }

        public Admin(string acces, int id, string name, string firstname) : this(id,name,firstname)
        {
            this.Acces = acces;
        }
    }
}
