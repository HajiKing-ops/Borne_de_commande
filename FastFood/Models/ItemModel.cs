
using FastFood.Config;
using FastFood.DTOs;
using MySql.Data.MySqlClient;

namespace FastFood.Models
{
    internal class ItemModel
    {
        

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


    }
}
