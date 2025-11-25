using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Banque9.Classes
{
    internal class Banque
    {
        #region Propriétés
        public string NomDeLaBanque { get; set; }

        public Dictionary<string, Compte> ListeDeCompte = new Dictionary<string, Compte>();
        #endregion

        #region Indexeurs
        public Compte this[string numeroCompte]
        {
            get
            {
                Compte courant = null;

                foreach (KeyValuePair<string, Compte> compte in ListeDeCompte)
                {
                    if (compte.Key == numeroCompte)
                    {
                        courant = compte.Value;
                    }
                }

                return courant;
            }
        }
        #endregion

        #region Methodes
        public void Ajouter(Compte compte)
        {
            ListeDeCompte.Add(compte.Numero, compte);
        }
        public void Supprimer(string numeroCompte)
        {
            ListeDeCompte.Remove(numeroCompte);
        }
        public decimal AvoirDesComptes(Personne titulaire)
        {
            decimal result = 0;

            foreach (KeyValuePair<string, Compte> compteEtId in ListeDeCompte)
            {
                if (compteEtId.Value.Titulaire == titulaire)
                {
                    result += +compteEtId.Value.Solde;
                }
            }

            return result;
        }
        #endregion
    }
}
