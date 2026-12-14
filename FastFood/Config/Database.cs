using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace FastFood.Config
{
    internal class Database
    {
        
        string connectionString = "Server=localhost;Database=FastFood;Uid=root;pwd=;";
        public MySqlConnection GetConnection() 
        {
            return new MySqlConnection(connectionString);
        }

    }
}
