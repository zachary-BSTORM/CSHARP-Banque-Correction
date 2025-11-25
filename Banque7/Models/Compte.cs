using Banque7.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque7.Models
{
    internal abstract class Compte : IBanker , ICustomer
    {
        public Personne Titulaire { get; set; }

        public string Numero { get; set; }

        private double _solde;

        private double _ligneDeCredit;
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

        public static double operator +(Compte compte)
        {
            double resultat = 0;

            if (compte._solde > 0)
            {
                resultat = compte._solde;
            }

            return resultat;
        }

        public void Retrait(double montant)
        {
            if (montant <= 0)
            {
                return;
            }
            else
            if (montant < Solde)
            {
                Solde -= montant;
            }
        }

        public void Depot(double montant)
        {
            if (montant <= 0)
            {
                return;
            }
            else
            {
                Solde += montant;
            }
        }

        protected abstract double CalculInteret();

        public void AppliquerInteret()
        {
            Solde += CalculInteret();
        }
    }
}
