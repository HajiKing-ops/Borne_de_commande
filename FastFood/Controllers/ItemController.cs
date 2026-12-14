using System;
using System.Collections.Generic;
using System.Text;
using FastFood.Models;
using FastFood.DTOs;
using FastFood.Views;



namespace FastFood.Controllers
{
    internal class ItemController
    {
        private readonly FrmCatalogue view;

        public ItemController(FrmCatalogue view)
        {
            this.view = view;
        }

        public void ChargeItems() 
        {
            List<ItemsDtos> items = new List<ItemsDtos>();
            try
            {
                items = ItemModel.GetAllItems();
            }
            catch (Exception ex)
            {
                view.AfficherMessage("failed" + ex.Message);
                return;
            }
            
            if (!items.Any())
            {
                view.AfficherMessage("Aucun produit disponible.");
                return;
            }
            view.AfficherItems(items);

        }
    }
}
