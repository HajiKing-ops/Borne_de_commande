using FastFood.Config;
using FastFood.DTOs;

using MySql.Data.MySqlClient;
using Mysqlx.Crud;

namespace FastFood.Models
{
    internal class CommandeModel
    {
        // Crée une nouvelle commande avec le statut EN_COURS
        // et retourne son numéro généré automatiquement.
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
        // Décrémente le stock d'un produit uniquement si
        // la quantité demandée est positive et disponible.
        // Effectue une mise à jour atomique pour éviter
        // les problèmes de concurrence.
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


        // Verrouille la commande pendant la transaction
        // et vérifie que son statut est EN_COURS.
        // Empêche notamment la double validation d'une commande.
        internal static bool VerrouillerCommande(int numCommande, MySqlConnection connexion, MySqlTransaction transaction)
        {
            var query = "select statut from commandes where num_commande = @numCommande for update";
            using (var command = new MySqlCommand(query, connexion, transaction))
            {
                command.Parameters.AddWithValue("@numCommande", numCommande);
                var status = command.ExecuteScalar();
                return Convert.ToString(status) == "EN_COURS";
            }

        }


        // Récupère et verrouille les lignes du panier
        // associées à une commande.
        // Trie les produits par identifiant afin de réduire
        // les risques d'interblocage (deadlock).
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


        // Modifie le statut de la commande de EN_COURS à VALIDEE
        // au sein de la transaction en cours.
        private static bool MarquerCommandeValidee(int numCommande, MySqlConnection connexion, MySqlTransaction transaction)
        {
            var query = "UPDATE commandes SET statut = 'VALIDEE' WHERE num_commande = @numCommande and statut = 'EN_COURS'";
            using (var command = new MySqlCommand(query, connexion, transaction))
            {
                command.Parameters.AddWithValue("@numCommande", numCommande);
                return command.ExecuteNonQuery() == 1;
            }
        }



        // Valide une commande dans une transaction SQL.
        // Vérifie son statut, son contenu et la disponibilité des stocks.
        // Confirme toutes les modifications en cas de succès (COMMIT)
        // ou les annule en cas d'échec (ROLLBACK).
        // Garantit l'atomicité de la validation.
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
        public static bool AnnulerCommande(int numCommande)
        {
            using (var connexion = Database.GetConnection())
            {
                connexion.Open();
                string query = "Update commandes set statut = 'ANNULEE' WHERE num_commande = @numCommande\r\nAND statut = 'EN_COURS';";
                using (var command = new MySqlCommand(query, connexion))
                {
                    command.Parameters.AddWithValue("@numCommande", numCommande);
                    var resultat = command.ExecuteNonQuery();
                    return resultat  == 1;
                }
            }
        }
    }
}
