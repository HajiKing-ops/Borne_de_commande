using FastFood.Config;
using FastFood.DTOs;
using System;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Text;
using MySqlX.XDevAPI.Common;

namespace FastFood.Models
{
    public class PanierModel
    {

        public static int GetQuantiteExistante(int idItem, int numCommande)
        {
            using (var connexion = Database.GetConnection())
            {
                connexion.Open();
                string query = "select quantite from paniers where id_item = @idItem AND  num_commande = @numCommande";
                using (var command = new MySqlCommand(query, connexion))
                {
                    command.Parameters.AddWithValue("@idItem", idItem);
                    command.Parameters.AddWithValue("@numCommande", numCommande);
                    object? resultat = command.ExecuteScalar();
                    return Convert.ToInt32(resultat);
                }

            }
        }

        
        public static bool AjouterProduit(int idItem, int numCommande, int quantite)
        {
            using (var connexion = Database.GetConnection())
            {
                connexion.Open();
                string query = "insert into paniers (id_item, num_commande, quantite) values (@id_item, @num_commande, @quantite)";
                using (var command = new MySqlCommand(query, connexion))
                {
                    command.Parameters.AddWithValue("@id_item", idItem);
                    command.Parameters.AddWithValue("@num_commande", numCommande);
                    command.Parameters.AddWithValue("@quantite", quantite);
                    var resultat = command.ExecuteNonQuery();
                    return resultat == 1;
                }
            }
        }
        public static bool ModifierQuantite(int idItem, int numCommande, int quantite)
        {
            using (var connexion = Database.GetConnection())
            {
                connexion.Open();
                string query = "update paniers set quantite = quantite + @quantite where id_item = @idItem AND num_commande = @numCommande";
                using (var command = new MySqlCommand(query, connexion))
                {
                    command.Parameters.AddWithValue("@idItem", idItem);
                    command.Parameters.AddWithValue("@numCommande", numCommande);
                    command.Parameters.AddWithValue("@quantite", quantite);
                    var resultat = command.ExecuteNonQuery();
                    return resultat == 1;
                }
            }
        }

        public static bool AjouterAuPanier(int idItem, int numCommande, int quantite)
       
        {
            if (quantite <= 0)
            {
                return false;
            }
            var stock = ItemModel.GetStock(idItem);
            if (stock <= 0 || stock == null)
            {
                return false ;
            }
            var quantiteExistante = GetQuantiteExistante(idItem, numCommande);
            if (quantiteExistante + quantite > stock)
            {
                return false;
            }
          
            if (quantiteExistante > 0)
            {
                return ModifierQuantite(idItem, numCommande, quantite);
                
            }
            else {
               return AjouterProduit(idItem, numCommande, quantite);
               
            }
           
        }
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
        public static bool SupprimerProduit(int idPanier, int numCommande)
        {
            using (var connexion = Database.GetConnection())
            {
                connexion.Open();
                string query = "Delete from paniers where num_commande = @numCommande and id_panier = @idPanier";
                using (var command = new MySqlCommand(query, connexion))
                {
                    command.Parameters.AddWithValue("@numCommande", numCommande);
                    command.Parameters.AddWithValue("@idPanier", idPanier);
                    var resultat = command.ExecuteNonQuery();
                    return resultat == 1;
                }

            }
        }
        
    }
}