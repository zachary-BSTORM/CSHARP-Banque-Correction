using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventDemo
{
    internal class EditeurMessage
    {
        // Déclaration de l'événement
        public event EventHandler MessageChange;

        private string _message;

        public string Message
        {
            get { return _message; }
            set
            {
                _message = value;

                // Déclencher l'événement si quelqu'un est abonné
                MessageChange.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
//Création de l'événement MessageChange avec EventHandler.
//Déclenchement de l'événement lorsqu'on modifie la propriété Message.
//Abonnement à l'événement dans Main(), avec un gestionnaire qui affiche un message.
//Modification de Message déclenche l'événement et exécute le gestionnaire.