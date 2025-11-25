namespace ConsoleTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ClassEnfant enfant = new ClassEnfant();

            //enfant.Test();

            //enfant.afficheValeur();


            //ClassTest classeParent = enfant;


            //ClassEnfant classEnfant = (ClassEnfant)classeParent;





            //int valeur = 5;

            object i = 5M;// compte

            int? valeurEntiere = null;
            decimal? valeurDouble = null;
            long? valeurLong = null;

            switch (i)
            {
                case int a:// courant
                        Console.WriteLine($" l'objet i est de type : {a.GetType()}");
                    valeurEntiere = a;

                    //private double _ligneDeCredit;
                    //private double _solde;
                    //public Personne Titulaire { get; set; }
                    //public string Numero { get; set; }

                    break;


                case decimal  a:// epargne
                    Console.WriteLine($" l'objet i est de type : {a.GetType()}");
                    valeurDouble = a;
                    //private double _ligneDeCredit;
                    //public DateTime DateDernierRetrait { get; set; }
                    break;

                case long a:
                    Console.WriteLine($" l'objet i est de type : {a.GetType()}");
                    valeurLong = a;
                    break;
            }

            if (valeurEntiere != null)
            {

            }



        }
    }
}
