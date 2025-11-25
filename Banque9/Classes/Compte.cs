using Banque9.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque9.Classes
{
    public abstract class Compte : IBanker, ICustomer
    {

        #region Propriétés
        private decimal _solde;
        public string Numero { get; private set; }
        public Personne Titulaire { get; set; }
        public decimal Solde { get; }
        #endregion

        #region Constructeurs
        protected Compte(string numero, Personne titulaire)
        {
            Numero = numero;
            Titulaire = titulaire;
        }
        protected Compte(string numero, Personne titulaire, decimal solde)
        {
            Numero = numero;
            Titulaire = titulaire;
            Solde = solde;
        }
        #endregion


        #region Methodes
        public static decimal operator +(Compte compte)
        {
            decimal result = 0;

            if (compte._solde > 0)
            {
                result += compte._solde;
            }

            return result;
        }
        public virtual void Retrait(decimal montant)
        {
            if (montant < 0)
            {
                Console.WriteLine("Montant non valide");
                return;
            }
            if (_solde < montant)
            {
                throw new SoldeInsuffisantException();

            }
            _solde -= montant;
        }
        public virtual void Depot(decimal montant)
        {
            if (montant < 0)
            {
                Console.WriteLine("Montant non valide");
                return;
            }
            else
                if (montant < 0)
            {
                throw new ArgumentOutOfRangeException("le montant doit etre superieur a 0");
            }
            _solde += montant;
        }
        protected abstract decimal CalculInteret();
        public void AppliquerInteret()
        {
            _solde += CalculInteret();
        }
        #endregion
    }
}
