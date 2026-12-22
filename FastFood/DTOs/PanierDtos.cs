using System;
using System.Collections.Generic;
using System.Text;

namespace FastFood.DTOs
{
    public class PanierDtos
    {
        public int idPanier { set; get; }
        public int idItem { set; get; }
        public string nom { set; get; }
        public string image { set; get; }
        public decimal prix { set; get; }
        public int quantite { set; get; }
        public decimal sousTotal { set; get; }
    }
}
