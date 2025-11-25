using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque10.Exceptions
{
    internal class SoldeInsuffisantException : Exception
    {
        public string _message = "Le solde est insuffissant";
    }
}
