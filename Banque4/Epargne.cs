using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque4
{
    internal class Epargne : Compte
    {
        //public string Numero { get; set; }
        //public double Solde { get; private set; }
        //public Personne Titulaire { get; set; }
        //public void Depot(double montant)
        //{
        //    if (montant < 0)
        //    {
        //        Console.WriteLine("le montant doit etre superieur a 0");
        //    }
        //    else
        //    {
        //        Solde += montant;
        //    }
        //}

        public DateTime DateDernierRetrait { get; set; }

        public override void Retrait(double montant)
        {
                base.Retrait(montant);
            DateDernierRetrait = DateTime.Now;
        }


    }
}
