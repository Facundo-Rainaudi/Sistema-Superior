using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient; //Libreria para poder conectar con la base de datos.

namespace SistemaSuperior.Gestores
{
    internal class GestorBD
    {
        private MySqlConnection conexion;
        private static string server = "localhost";
        private static string database = "sistemasuperior";

        public static MySqlConnection conectar()
        {
            string connectionString = $"Server={server}; Database={database}; user id= root; pass=;";
            MySqlConnection conexion = new MySqlConnection(connectionString);

            try
            {
                conexion.Open();
                //MessageBox.Show("Conexión exitosa a la base de datos", "Datos");
            }
            catch
            {
                MessageBox.Show($"Error al conectar a la base de datos", "Error");
            }
            return conexion;
        }
    }
}