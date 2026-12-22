using FastFood.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FastFood.Controllers
{
    internal class CommandeController
    {
        //Demande la création d'une commande au modèle et retourne son identifiant
        public int CreerCommande() 
        {
            var id = CommandeModel.CreerCommande();
            return id;
        }
    }
}
