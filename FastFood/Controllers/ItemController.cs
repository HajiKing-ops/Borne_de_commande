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
        // Charge les produits du catalogue et les transmet à la vue
        public void ChargeItems() 
        {
            List<ItemsDtos> items = new List<ItemsDtos>();
            try
            {
                items = ItemModel.GetAllItems();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                view.AfficherMessage("failed");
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
