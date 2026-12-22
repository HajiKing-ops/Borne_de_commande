using FastFood.Config;
using FastFood.DTOs;
using MySql.Data.MySqlClient;
using System.Transactions;

namespace FastFood.Models
{
    public class PanierModel
    {
        // Récupère la quantité d'un produit déjà présent dans le panier
        public static int GetQuantiteExistante(int idItem, int numCommande, MySqlConnection connexion, MySqlTransaction transaction)
        {          
                string query = "select quantite from paniers where id_item = @idItem AND  num_commande = @numCommande";
                using (var command = new MySqlCommand(query, connexion, transaction))
                {
                    command.Parameters.AddWithValue("@idItem", idItem);
                    command.Parameters.AddWithValue("@numCommande", numCommande);
                    object? resultat = command.ExecuteScalar();
                    return Convert.ToInt32(resultat);
                }
        }

        // Insère un nouveau produit dans le panier de la commande
        public static bool AjouterProduit(int idItem, int numCommande, int quantite, MySqlConnection connexion, MySqlTransaction transaction)
        {
                string query = "insert into paniers (id_item, num_commande, quantite) values (@id_item, @num_commande, @quantite)";
                using (var command = new MySqlCommand(query, connexion, transaction))
                {
                    command.Parameters.AddWithValue("@id_item", idItem);
                    command.Parameters.AddWithValue("@num_commande", numCommande);
                    command.Parameters.AddWithValue("@quantite", quantite);
                    var resultat = command.ExecuteNonQuery();
                    return resultat == 1;
                }
            
        }
        //Augmente la quantité d'un produit déjà présent dans le panier
        public static bool ModifierQuantite(int idItem, int numCommande, int quantite, MySqlConnection connexion, MySqlTransaction transaction)
        {
                string query = "update paniers set quantite = quantite + @quantite where id_item = @idItem AND num_commande = @numCommande";
                using (var command = new MySqlCommand(query, connexion, transaction))
                {
                    command.Parameters.AddWithValue("@idItem", idItem);
                    command.Parameters.AddWithValue("@numCommande", numCommande);
                    command.Parameters.AddWithValue("@quantite", quantite);
                    var resultat = command.ExecuteNonQuery();
                    return resultat == 1;
                }
            
        }

        // Vérifie le statut et le stock avant d'ajouter un produit au panier dans une transaction
        public static bool AjouterAuPanier(int idItem, int numCommande, int quantite)
       
        {

            if (quantite <= 0)
            {
                return false;
            }
            using (var connexion = Database.GetConnection())
            {
                connexion.Open();
                using (var transaction = connexion.BeginTransaction())
                {
                    try
                    {
                        if (!CommandeModel.VerrouillerCommande(numCommande, connexion, transaction))
                        {
                            transaction.Rollback();
                            return false;
                        }
                        var stock = ItemModel.GetStock(idItem, connexion, transaction);
                        if (stock <= 0 || stock == null)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        var quantiteExistante = GetQuantiteExistante(idItem, numCommande, connexion, transaction);
                        if (quantiteExistante + quantite > stock)
                        {
                            transaction.Rollback();
                            return false;
                        }
                        bool resultat;
                        if (quantiteExistante > 0)
                        {
                            
                            resultat = ModifierQuantite(idItem, numCommande, quantite, connexion, transaction);

                        }
                        else
                        {
                            resultat = AjouterProduit(idItem, numCommande, quantite, connexion, transaction);

                        }
                        if (resultat)
                        {
                            transaction.Commit();
                            return true;
                        }
                        else {
                            transaction.Rollback();
                            return false;
                        }
                        
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine(ex);
                        }
                        throw;
                    }
                }
            }
        }

        // >Récupère les produits du panier avec leurs quantités et sous-totaux
        public static List<PanierDtos> GetPaniers(int numCommande)
        {
            List<PanierDtos> items = new List<PanierDtos>();
            using (var connexion = Database.GetConnection())
            {
                connexion.Open();
                string query = "SELECT p.id_panier, i.id_item, i.nom, i.image, i.prix, p.quantite, i.prix * p.quantite AS sous_total FROM items i INNER JOIN paniers p ON i.id_item = p.id_item WHERE p.num_commande = @numCommande;";
                using (var command = new MySqlCommand(query, connexion))
                {
                    command.Parameters.AddWithValue("@numCommande", numCommande);
                    using (var reader = command.ExecuteReader())
                    {

                        while (reader.Read())
                        {
                            PanierDtos item = new PanierDtos();
                            item.idItem = reader.GetInt32("id_item");
                            item.nom = reader.GetString("nom");
                            item.prix = reader.GetDecimal("prix");
                            item.image = reader.GetString("image");
                            item.idPanier = reader.GetInt32("id_panier");
                            item.quantite = reader.GetInt32("quantite");
                            item.sousTotal = reader.GetDecimal("sous_total");
                            items.Add(item);
                        }
                     
                    }
                }
            }
            return items;

        }

        // Supprime un produit du panier après avoir vérifié et verrouillé la commande
        public static bool SupprimerProduit(int idPanier, int numCommande)
        {
            using (var connexion = Database.GetConnection())
            {
                connexion.Open();
                using (var transaction = connexion.BeginTransaction())
                {
                    try
                    {
                        if (!CommandeModel.VerrouillerCommande(numCommande, connexion, transaction))
                        {
                            transaction.Rollback();
                            return false;
                        }
                        string query = "Delete from paniers where num_commande = @numCommande and id_panier = @idPanier";
                        using (var command = new MySqlCommand(query, connexion, transaction))
                        {
                            command.Parameters.AddWithValue("@numCommande", numCommande);
                            command.Parameters.AddWithValue("@idPanier", idPanier);
                            var resultat = command.ExecuteNonQuery();

                            if (resultat == 1)
                            {
                                transaction.Commit();
                                return true;
                            }
                            else {
                                transaction.Rollback();
                                return false;
                            }

                        }
                        
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine(ex);
                        }
                        throw;
                    }
                }

            }
        }
        
    }
}