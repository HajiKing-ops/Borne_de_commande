using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace FastFood.Config
{
    internal class Database
    {
        
        private static readonly string connectionString = "Server=localhost;Database=FastFood;Uid=root;pwd=;";
        public static MySqlConnection GetConnection() 
        {
            return new MySqlConnection(connectionString);
        }

    }
}
