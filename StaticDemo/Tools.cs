using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticDemo
{
    internal static class Tools
    {
        public static string AfficherConnection(ConnexionDbNom connexion)
        {
          return connexion.Adresse;
        }
    }
}
