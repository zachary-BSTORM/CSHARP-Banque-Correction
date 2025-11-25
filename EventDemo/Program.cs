

// Création d'un objet de la classe
using EventDemo;

EditeurMessage editeur = new EditeurMessage();

// Abonnement à l'événement
editeur.MessageChange += (sender, e) =>
{
    Console.WriteLine("Le message a été modifié !");
};

// Changer le message => L'événement est déclenché
editeur.Message = "Bonjour !";  // Affiche : "Le message a été modifié !"
editeur.Message = "Nouvelle mise à jour";  // Affiche : "Le message a été modifié !"