using InterfaceDemo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceDemo.Models.AnimalReel
{
    internal class Loutre : IAquatique, ITerrestre
    {
        public string Ocean { get ; set; }
        public string Pays { get; set; }

        public void Nage()
        {
            Console.WriteLine("Nage");
        }

        public void SeDeplacer()
        {
            Console.WriteLine("Se Deplace");
        }
    }
}
