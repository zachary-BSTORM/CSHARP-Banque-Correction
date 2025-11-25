using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest
{
    public class ClassEnfant : ClassTest , IMethodeAImplementer
    {

        public string Name {get; init; }

        public void AfficheValeur()
        {
            Console.WriteLine("message");
        }

        public void CalculValeur(int a, int b)
        {
            Console.WriteLine(a+b);
        }
    }
}
