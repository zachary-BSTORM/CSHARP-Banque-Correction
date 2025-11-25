namespace DelegateDemo
{
    internal class Program
    {
        delegate void MyDelegate();

        delegate void MyDelegateAnonym();
        static void Main(string[] args)
        {

            void AfficheEtape1()
            {
                Console.WriteLine("Étape 1 ");
            }

            void AfficheEtape2()
            {
                Console.WriteLine("Étape 2 ");
            }

            void AfficheEtape3()
            {
                Console.WriteLine("Étape 3 ");
            }

            void AfficheEtape4()
            {
                Console.WriteLine("Étape 4 ");
            }


            MyDelegate printMessage;


            printMessage = AfficheEtape1;
            printMessage += AfficheEtape2;
            printMessage += AfficheEtape3;
            printMessage += AfficheEtape4;


            printMessage();

            printMessage -= AfficheEtape3;



            // Anonyme
            MyDelegateAnonym anonyme = delegate()
            {
                Console.WriteLine("Étape 5 ");
            };



        }
    }
}
