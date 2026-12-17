using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace FastFood.Config
{
    internal class Database
    {
        
        private static readonly string connectionString = "Server=127.0.0.1;Port=3308;Database=FastFood;Uid=root;pwd=caribou;";
        
        public static MySqlConnection GetConnection() 
        {
            return new MySqlConnection(connectionString);
        }

    }
}
