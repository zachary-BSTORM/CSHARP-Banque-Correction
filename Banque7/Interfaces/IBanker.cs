using Banque7.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque7.Interfaces
{
    internal interface IBanker : ICustomer
    {
        Personne Titulaire { get; }

        string Numero { get; }

        //double LigneDeCredit { get; set; }

        void AppliquerInteret();
    }
}
