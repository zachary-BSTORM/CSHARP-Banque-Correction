using InterfaceDemo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceDemo.Models.AnimalReel
{
    internal class Poisson : IAquatique
    {
        public string Ocean  { get;  set;  }

        public void Nage()
        {
            Console.WriteLine("il nage");
        }
    }
}
