

using StaticDemo;

ConnexionDbNom connexion = new ConnexionDbNom();

connexion.Adresse = "LocalHost";


string connexionString = Tools.AfficherConnection(connexion);