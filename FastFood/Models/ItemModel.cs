
using FastFood.Config;
using FastFood.DTOs;
using MySql.Data.MySqlClient;

namespace FastFood.Models
{
    public  class ItemModel
    {
        // Récupère tous les produits du catalogue 
        public static List<ItemsDtos> GetAllItems() {
            List<ItemsDtos> items = new List<ItemsDtos>();

                using (var connexion = Database.GetConnection())
                {
                    connexion.Open(); //opening the connection 
                    string query = "SELECT * FROM items";
                    using (var command = new MySqlCommand(query, connexion))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ItemsDtos item = new ItemsDtos();
                                item.idItem = reader.GetInt32("id_item");
                                item.nom = reader.GetString("nom");
                                item.prix = reader.GetDecimal("prix");
                                item.image = reader.GetString("image");
                                item.stock = reader.GetInt32("stock");
                                item.description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString("description");
                                items.Add(item);

                            }
                        }
                    }
            }
            

            return items;
        }

        //Récupère le stock disponible d'un produit dans la transaction en cours

        public static int? GetStock(int idItem, MySqlConnection connexion, MySqlTransaction transaction)
        {
                string query = "select stock from items where id_item = @idItem";
                using (var command = new MySqlCommand(query, connexion, transaction))
                {
                    command.Parameters.AddWithValue("@idItem", idItem);
                    object? resultat = command.ExecuteScalar();
                    return resultat == null ? null : Convert.ToInt32(resultat);
                };
            
        }


    }
}
