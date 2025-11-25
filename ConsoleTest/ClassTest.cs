using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest
{
    public class ClassTest : IMethodeAImplementer
    {

        private int valeur;

        protected int Valeur 
        { 
            get => valeur; 
            set => valeur = value; 
        }

        public void Test()
        {
            Valeur = 5;
        }


        public void afficheValeur()
        {
            Console.WriteLine(Valeur);
        }

        public void AfficheValeur()
        {
            Console.WriteLine("autreMessage");
        }

        public void CalculValeur(int a, int b)
        {
            Console.WriteLine(a*b);
        }
    }
}
