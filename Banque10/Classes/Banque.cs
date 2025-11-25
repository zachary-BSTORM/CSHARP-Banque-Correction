using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque10.Classes
{
    class Banque
    {
        public string Nom { get; set; }

        private Dictionary<string, Compte> _listeCompte = new Dictionary<string, Compte>();

        public Compte this[string Numero]
        {
            get
            {
                Compte compte;
                _listeCompte.TryGetValue(Numero, out compte);
                return compte;
            }

            set
            {
                _listeCompte[Numero] = value;
            }
        }

        public void Ajouter(Compte compte)
        {
            if (_listeCompte.ContainsKey(compte.Numero))
            {
                Console.WriteLine("Erreur, compte existant!");
                return;
                //to-do: remplacer par une erreur
            }

            _listeCompte.Add(compte.Numero, compte);

            compte.PassageEnNégatifEvent += PassageEnNegatifAction;
        }

        public void Supprimer(string Numero)
        {
            if (!_listeCompte.ContainsKey(Numero))
            {
                Console.WriteLine("Compte inexistant.");
                return;
                //to-do exception
            }

            _listeCompte.Remove(Numero);
            Console.WriteLine($"Compte {Numero} supprimé.");
        }

        // Ajouter une méthode « AvoirDesComptes » à la classe « Banque » recevant en paramètre le titulaire(Personne) qui calculera les avoirs de tous ses comptes en utilisant l’opérateur « + ».

        public double AvoirDesComptes(Personne personne)
        {
            double avoir = 0;

            foreach (Compte compte in _listeCompte.Values)
            {
                if (personne.Equals(compte.Titulaire))
                {
                    avoir += compte;
                }
            }
            return avoir;
        }
    }
}
