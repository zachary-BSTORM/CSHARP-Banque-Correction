using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque8.Classes
{
    internal class Banque
    {
        private string _nom;

        public string Nom
        {
            get
            {
                return _nom;
            }
            set
            {

                _nom = value;

            }
        }

        public Dictionary<string, Compte> Comptes = new Dictionary<string, Compte>();

        public Compte this[string numero]
        {
            get
            {
                return Comptes[numero];
            }
            set
            {
                Comptes[numero] = value;
            }
        }

        public void AjouterCompte(Compte compte)
        {
            Comptes.Add(compte.Numero, compte);
        }

        public void SupprimerCompte(string numero)
        {
            Comptes.Remove(numero);
        }

        public double AvoirDesComptes(Personne titulaire)
        {
            double avoir = 0;

            foreach (Compte compte in Comptes.Values)
            {
                if (titulaire.Equals(compte.Titulaire))
                {
                    avoir += +compte;
                }
            }
            return avoir;
        }
    }
}
