using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionsDemo
{
    internal class MonException : Exception
    {
        public string Message = "Message de mon choix";
    }
}
