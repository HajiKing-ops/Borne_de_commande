using FastFood.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FastFood.Controllers
{
    internal class CommandeController
    {
        public int CreerCommande() 
        {
            var id = CommandeModel.CreerCommande();
            return id;
        }
    }
}
