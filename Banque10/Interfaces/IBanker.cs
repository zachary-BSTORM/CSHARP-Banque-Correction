using Banque10.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banque10.Interfaces
{
    internal interface IBanker
    {
        double Solde { get; }

        Personne Titulaire { get; }

        string Numero { get; }

        void Depot(double montant);

        void Retrait(double montant);
    }
}
