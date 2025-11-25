using InterfaceDemo.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceDemo.Models.AnimalReel
{
    internal class Chien : ITerrestre
    {
        public string Pays { get; set; }

        public void SeDeplacer()
        {
            Console.WriteLine("se deplace");
        }
    }
}
