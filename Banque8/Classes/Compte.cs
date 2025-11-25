using Banque8.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque8.Classes
{
    internal abstract class Compte : IBanker, ICustomer
    {
        public Personne Titulaire { get; private set; }

        public string Numero { get; private set; }

        private double _solde;

        private double _ligneDeCredit;
        public double Solde
        {
            get
            {
                return _solde;
            }
           private set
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
          private  set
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

        public Compte(string numero , Personne titulaire)
        {
            Numero = numero;
            Titulaire = titulaire;
        }

        public Compte(string numero,Personne titulaire ,double solde ) : this(numero,titulaire)
        {
            Solde = solde;
        }

        public Compte(string numero, Personne titulaire, double solde, double ligneDeCredit) : this(numero, titulaire, solde)
        {
            LigneDeCredit = ligneDeCredit;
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
