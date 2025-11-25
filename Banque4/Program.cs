namespace Banque4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Personne personne = new Personne();
            personne.Nom = "Dupont";
            personne.Prenom = "Jean";
            personne.DateDeNaissance = new System.DateTime(1980, 1, 1);

            Courant courant = new Courant();
            courant.Titulaire = personne;
            courant.Numero = "123456";
            courant.SetLigneDeCredit(1000);

            Banque banque = new Banque();
            banque.AjouterCompte(courant);

            courant.Depot(1000);
            Console.WriteLine(banque.AvoirDesComptes(personne));


            Console.WriteLine($"{courant.Titulaire.Nom} possede le compte {courant.Numero} avec un montant de {courant.Solde}");


        }
    }
}
