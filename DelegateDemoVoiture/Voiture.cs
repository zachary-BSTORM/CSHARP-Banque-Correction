using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateDemoVoiture
{
    class Voiture
    {
        public string Plaque { get; set; }

        public Voiture(string plaque)
        {
            this.Plaque = plaque;
        }
    }
}
