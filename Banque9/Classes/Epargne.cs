using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque9.Classes
{
    internal class Epargne : Compte
    {
        #region Propriétés
        private decimal solde { get; set; }
        public DateTime DateDernierRetrait { get; set; }
        #endregion
        #region Constructeur
        public Epargne(string numero, Personne titulaire)
            : base(numero, titulaire)
        {
        }

        public Epargne(string numero, Personne titulaire, decimal solde)
            : base(numero, titulaire, solde)
        {
        }
        #endregion

        #region Methodes
        public override void Retrait(decimal montant)
        {
            if (this.solde > montant)
            {
                this.solde -= montant;
            }
        }

        public override void Depot(decimal montant)
        {
            this.solde += montant;
        }

        protected override decimal CalculInteret()
        {
            return ((solde / 100M) * 4.5M);
        }
        #endregion
    }
}
