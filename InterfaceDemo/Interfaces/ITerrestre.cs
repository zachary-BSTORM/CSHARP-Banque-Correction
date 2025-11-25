using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceDemo.Interfaces
{
    internal interface ITerrestre
    {
        public string Pays { get; set; }

        void SeDeplacer();
    }
}
