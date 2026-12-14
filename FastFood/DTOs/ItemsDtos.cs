using System;
using System.Collections.Generic;
using System.Text;

namespace FastFood.DTOs
{
    internal class ItemsDtos
    {
        public int idItem { set; get; }
        public string? description { set; get; }
        public string? nom { set; get; }
        public decimal prix { set; get; }
        public string? image { set; get; }
        public int stock { set; get; }
    }
}
