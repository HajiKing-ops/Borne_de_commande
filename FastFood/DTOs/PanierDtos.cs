using System;
using System.Collections.Generic;
using System.Text;

namespace FastFood.DTOs
{
    public class PanierDtos
    {
        public int idPanier { set; get; }
        public int numCommande { set; get; }
        public int idItem { set; get; }
        public int quantite { set; get; }
        public DateTime dateAjout { set;  get; }
    }
}
