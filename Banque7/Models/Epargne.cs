using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque7.Models
{
    internal class Epargne : Compte
    {
        public DateTime DateDernierRetrait { get; set; }

        public void Retrait(double montant)
        {
            base.Retrait(montant);
            DateDernierRetrait = DateTime.Now;
        }

        protected override double CalculInteret()
        {
            return (Solde / 100) * 4.5;
        }
    }
}
