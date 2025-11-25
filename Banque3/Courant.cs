using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque3
{
    internal class Courant
    {
        private double _ligneDeCredit;

        private double _solde;

        public Personne Titulaire { get; set; }

        public string Numero { get; set; }


        public double Solde
        {
            get
            {
                return _solde;
            }

            set
            {
                if (value < 0)
                {
                    return;
                }
                else
                {
                    _solde = value;
                }
            }
        }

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

        public void Retrait(double montant)
        {
            if (montant > _solde + _ligneDeCredit)
            {
                Console.WriteLine("le solde est insuffisant");
            }
            else
            {
                _solde -= montant;
            }
        }

        public void Depot(double montant)
        {
            if (montant < 0)
            {
                Console.WriteLine("le montant doit etre superieur a 0");
            }
            else
            {
                _solde += montant;
            }
        }


        public static double operator +(Courant compte)
        {
            double resultat = 0;

            if(compte._solde > 0)
            {
                resultat =  compte._solde;
            }

            return resultat;
        }
    }
}
