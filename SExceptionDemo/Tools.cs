using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SExceptionDemo
{
    internal static class Tools
    {
        public static int? Getnumber()
        {
                int? value = null;
            try
            {
                bool isCorrect = false;

                while (isCorrect == false)
                {
                    Console.WriteLine("entrez un nombre positif");
                    value = int.Parse(Console.ReadLine());
                    if(value != null)
                    {
                        isCorrect = true;
                    }
                }

            }
            catch(MyException ex)
            {
                //Console.WriteLine(ex.MonErreur);

                new MyException("dfjsdlkf");
            }
            catch(ArgumentOutOfRangeException ex)
            {
                throw new Exception("Erreur lors de la récupération du nombre", ex); ;
            }
            finally
            {
                Console.WriteLine("Fin");
            }

                return value;
        }
    }
}
