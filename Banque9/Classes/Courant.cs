using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque9.Classes
{
    public class Courant : Compte
    {
        #region Attributs
        private decimal _solde;
        private decimal _ligneDeCredit;
        #endregion

        #region Propriétés
        public decimal Solde
        {
            get { return _solde; }
            private set
            {
                if (value < -LigneDeCredit)
                {
                    Console.WriteLine("Impossible de depasser la ligne de crédit");
                    return;
                }
                _solde = value;
            }
        }
        public decimal LigneDeCredit
        {
            get { return _ligneDeCredit; }
            set
            {
                if (value < 0)
                {
                    throw new InvalidOperationException("La ligne de crédit doit être positive");
                }
                _ligneDeCredit = value;
            }
        }
        #endregion

        #region Constructeurs
        public Courant(string numero, Personne titulaire, decimal ligneDeCredit)
            : base(numero, titulaire)
        {
            this._ligneDeCredit = ligneDeCredit;

        }
        #endregion

        #region Méthodes
        public override void Retrait(decimal montant)
        {
            if (montant < 0)
            {
                Console.WriteLine("Montant non valide");
                return;
            }
            if (Solde + LigneDeCredit < montant)
            {
                Console.WriteLine("Fonds insuffisants");
                return;
            }
            Solde -= montant;
        }
        public override void Depot(decimal montant)
        {
            if (montant < 0)
            {
                Console.WriteLine("Montant non valide");
                return;
            }
            Solde += montant;
        }

        protected override decimal CalculInteret()
        {
            decimal interet = 0;
            if (_solde < 0)
            {
                interet = ((_solde / 100M) * 9.75M);

            }
            else
            if (_solde >= 0)
            {
                interet = ((_solde / 100M) * 3M);
            }
            return interet;
        }

        public static decimal operator +(Courant compte)
        {
            decimal result = 0;

            if (compte.LigneDeCredit > 0)
            {
                result += compte.LigneDeCredit;
            }

            if (compte.Solde > 0)
            {
                result += compte.Solde;
            }

            return result;
        }
        #endregion
    }
}
