using FastFood.Config;
using FastFood.DTOs;

using MySql.Data.MySqlClient;

namespace FastFood.Models
{
    internal class CommandeModel
    {
        public static int CreerCommande()
        {
            using (var connexion = Database.GetConnection())
            {
                connexion.Open();
                var query = "insert into commandes (statut) values ('EN_COURS') ";
                using (var command = new MySqlCommand(query, connexion))
                {
                    command.ExecuteNonQuery();
                    long id = command.LastInsertedId;
                    return (int)id;
                }

            }

        }

        public static bool DeduireStock(int idItem, int quantite, MySqlConnection connexion, MySqlTransaction transaction)
        {
            if (quantite <= 0)
            {
                return false;
            }
            var query = "UPDATE items SET stock = stock - @quantite WHERE id_item = @idItem AND stock >= @quantite";
            using (var command = new MySqlCommand(query, connexion, transaction))
            {
                command.Parameters.AddWithValue("@idItem", idItem);
                command.Parameters.AddWithValue("@quantite", quantite);
                var resultat = command.ExecuteNonQuery();
                return resultat == 1;
            }
        }
        private static bool VerrouillerCommande(int numCommande, MySqlConnection connexion, MySqlTransaction transaction)
        {
            var query = "select statut from commandes where num_commande = @numCommande for update";
            using (var command = new MySqlCommand(query, connexion, transaction))
            {
                command.Parameters.AddWithValue("@numCommande", numCommande);
                var status = command.ExecuteScalar();
                return Convert.ToString(status) == "EN_COURS";
            }

        }
        private static List<LigneCommandeDtos> GetLignesCommande(int numCommande, MySqlConnection connexion, MySqlTransaction transaction)
        {
            List<LigneCommandeDtos> items = new List<LigneCommandeDtos>();
            var query = "SELECT id_item, quantite from paniers where num_commande = @numCommande ORDER BY id_item for update";
            using (var command = new MySqlCommand(query, connexion, transaction))
            {
                command.Parameters.AddWithValue("@numCommande", numCommande);
                using (var reader = command.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        LigneCommandeDtos item = new LigneCommandeDtos();
                        item.idItem = reader.GetInt32("id_item");
                        item.quantite = reader.GetInt32("quantite");
                        items.Add(item);
                    }

                }
            }
            return items;
        }

        private static bool MarquerCommandeValidee(int numCommande, MySqlConnection connexion, MySqlTransaction transaction)
        {
            var query = "UPDATE commandes SET statut = 'VALIDEE' WHERE num_commande = @numCommande and statut = 'EN_COURS'";
            using (var command = new MySqlCommand(query, connexion, transaction))
            {
                command.Parameters.AddWithValue("@numCommande", numCommande);
                return command.ExecuteNonQuery() == 1;
            }
        }

        public static bool ValiderCommande(int numCommande)
        {
            using (var connexion = Database.GetConnection())
            {
                connexion.Open();
                using (var transaction = connexion.BeginTransaction())
                {
                    try
                    {
                        if (!VerrouillerCommande(numCommande, connexion, transaction))
                        {
                            transaction.Rollback();
                            return false;
                        }
                        var items = GetLignesCommande(numCommande, connexion, transaction);
                        if (!items.Any())
                        {
                            transaction.Rollback();
                            return false;
                        }
                        foreach (var item in items)
                        {
                            if (!DeduireStock(item.idItem, item.quantite, connexion, transaction))
                            {
                                transaction.Rollback();
                                return false;
                            }
                        }
                        if (!MarquerCommandeValidee(numCommande, connexion, transaction))
                        {
                            transaction.Rollback();
                            return false;
                        }
                        transaction.Commit();
                        return true;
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
