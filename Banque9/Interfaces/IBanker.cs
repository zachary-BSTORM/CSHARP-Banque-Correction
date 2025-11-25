using Banque9.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque9.Interfaces
{
    internal interface IBanker
    {
        decimal Solde { get; }

        Personne Titulaire { get; }

        string Numero { get; }

        void Depot(decimal montant);

        void Retrait(decimal montant);
    }
}
