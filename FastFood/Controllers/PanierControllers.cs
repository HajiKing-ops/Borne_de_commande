using FastFood.Models;
using FastFood.Views;

namespace FastFood.Controllers
{
    internal class PanierController
    {
        private readonly FrmProduit view;

        public PanierController(FrmProduit view)
        {
            this.view = view;
        }
        // Traite l'ajout d'un produit au panier et informe l'utilisateur du résultat
        public void AjouterAuPanier(int idItem, int numCommande, int quantite)
        {
            bool resultat = false;
            try {
                resultat = PanierModel.AjouterAuPanier(idItem, numCommande, quantite);

            } catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                view.AfficherMessage("Une erreur est survenue");
                return;
            }
            if (resultat)
            {
                view.AfficherMessage("Produit ajouté au panier");
                return;
            }else{
                
                view.AfficherMessage("Impossible d'ajouter le produit au panier");
                return;
            }



        }
    }   
}