using FastFood.Config;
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
    }
}
