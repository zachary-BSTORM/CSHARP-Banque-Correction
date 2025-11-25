using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque8.Classes
{
    internal class Courant : Compte
    {
        private double _ligneDeCredit;

        public double LigneDeCredit
        {
            get
            {
                return _ligneDeCredit;
            }
            set
            {
                if (value < 0)
                {
                    return;
                }
                else
                {
                    _ligneDeCredit = value;
                }
            }
        }

        public Courant(string numero,Personne titulaire) : base(numero,titulaire)
        {
            
        }

        public Courant(string numero, Personne titulaire,double solde) : base(numero, titulaire,solde)
        {

        }

        public Courant(string numero, Personne titulaire, double solde,double ligneDeCredit) : base(numero, titulaire, solde)
        {

        }

        public void Retrait(double montant)
        {
            if (montant > Solde + _ligneDeCredit)
            {
                Console.WriteLine("le solde est insuffisant");
            }
            else
            {
                Solde -= montant;
            }
        }

        protected override double CalculInteret()
        {
            double interet;

            if (Solde < 0)
            {
                interet = (Solde / 100) * 9.75;
            }
            else
            {
                interet = (Solde / 100) * 3;
            }
            return interet;
        }
    }
}
