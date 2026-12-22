using FastFood.DTOs;
using FastFood.Models;
using FastFood.Views;
using Org.BouncyCastle.Bcpg.Sig;
using System.Security.Cryptography;

namespace FastFood.Controllers
{
    internal class ConsultationPanierController
    {
        private readonly FrmPanier view;
        public ConsultationPanierController(FrmPanier view)
        {
            this.view = view;
        }
        //Charge les produits du panier et les transmet à la vue
        public void ChargePanier(int numCommande)
        {
            try
            {
                var items = PanierModel.GetPaniers(numCommande);
                view.AfficherPanier(items);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                view.AfficherMessage("Impossible de charger le panier");
            }
            

        }
        //Traite la suppression d'un produit et actualise le panier en cas de succès
        public void SupprimerProduit(int idPanier, int numCommande)
        {
            try
            {
                var resultat = PanierModel.SupprimerProduit(idPanier, numCommande);
                if (resultat)
                {
                    view.AfficherMessage("Suppression réussie");
                    ChargePanier(numCommande);
                }
                else
                {
                    view.AfficherMessage("Suppression échouée");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                view.AfficherMessage("Impossible de charger le produit");
            }

        }
        //Traite la validation de la commande et informe l'utilisateur du résultat
        public bool ValiderCommande(int numCommande) 
        {
            try
            {
                var resultat = CommandeModel.ValiderCommande(numCommande);
                if (resultat)
                {
                    view.AfficherMessage("Commande validée avec succès");
                    return true;
                }
                else
                {
                    view.AfficherMessage("Impossible de valider la commande");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                view.AfficherMessage("Une erreur est survenue");
                return false;
            }
        }

        //Traite l'annulation de la commande et informe l'utilisateur du résultat
        public bool AnnulerCommande(int numCommande)
        {
            try
            {
                var resultat = CommandeModel.AnnulerCommande(numCommande);
                if (resultat)
                {
                    view.AfficherMessage("Commande annulée avec succès");
                    return true;
                }
                else
                {
                    view.AfficherMessage("Impossible d'annuler la commande");
                    return false;
                }
            }catch (Exception ex) { 
                System.Diagnostics.Debug.WriteLine(ex);
                view.AfficherMessage("Une erreur est survenue");
                return false;
                }
            
        }
            

        
    }
}
