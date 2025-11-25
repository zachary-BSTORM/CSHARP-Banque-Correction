using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque8.Classes
{
    internal class Epargne : Compte
    {
        public DateTime DateDernierRetrait { get; private set; }

        public void Retrait(double montant)
        {
            base.Retrait(montant);
            DateDernierRetrait = DateTime.Now;
        }

        public Epargne(string numero , Personne titulaire) : base(numero,titulaire)
        {

        }

        public Epargne(string numero , Personne titulaire , double solde) : base(numero, titulaire, solde)
        {
        }

        protected override double CalculInteret()
        {
            return (Solde / 100) * 4.5;
        }
    }
}
