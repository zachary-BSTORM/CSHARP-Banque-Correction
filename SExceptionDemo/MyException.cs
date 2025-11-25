using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SExceptionDemo
{
    internal class MyException : Exception
    {
        public string MonErreur = "la valeur est une chaine de caractere";

        public MyException(string message)
        {
            Console.WriteLine("message");
        }
    }
}
