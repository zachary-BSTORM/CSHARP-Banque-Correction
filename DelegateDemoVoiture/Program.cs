namespace DelegateDemoVoiture
{
    internal class Program
    {
        delegate void VoitureDelegate(Voiture v);
        delegate void AnonymDelegate(Voiture v);
        static void Main(string[] args)
        {
            VoitureDelegate myDelegate;

            Voiture v = new Voiture("123ABC");

            myDelegate = Traiter;

            void Traiter(Voiture v)
            {
                PreparerVoiture(v);
                LaverVoiture(v);
                SechageVoiture(v);
                FinaliserVoiture(v);
            }

            void PreparerVoiture(Voiture voiture)
            {
                Console.WriteLine("Préparation de la voiture " + voiture.Plaque);
            }

            void LaverVoiture(Voiture voiture)
            {
                Console.WriteLine("Lavage de la voiture " + voiture.Plaque);
            }

            void SechageVoiture(Voiture voiture)
            {
                Console.WriteLine("Sechage de la voiture " + voiture.Plaque);
            }

            void FinaliserVoiture(Voiture voiture)
            {
                Console.WriteLine("Finalisation de la voiture " + voiture.Plaque);
            }


            AnonymDelegate anonymDelegate;

            anonymDelegate = delegate(Voiture v)
            {
                Console.WriteLine("Préparation de la voiture " + v.Plaque);
            };

            anonymDelegate += delegate (Voiture v)
            {
                Console.WriteLine("Lavage de la voiture " + v.Plaque);
            };

            anonymDelegate += delegate (Voiture v)
            {
                Console.WriteLine("Sechage de la voiture " + v.Plaque);
            };

            anonymDelegate += delegate (Voiture v)
            {
                Console.WriteLine("Finalisation de la voiture " + v.Plaque);
            };

            myDelegate(v);
            anonymDelegate(v);
        }
    }
}
