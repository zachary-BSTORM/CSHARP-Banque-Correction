using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque9.Interfaces
{
    internal interface ICustomer
    {
        decimal Solde { get; }

        void Depot(decimal montant);

        void Retrait(decimal montant);
    }
}
