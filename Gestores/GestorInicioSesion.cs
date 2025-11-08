using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaSuperior.Gestores
{
    internal class GestorInicioSesion
    {
        //Metodos
        public bool ValidarInicioSesion(string usuario, string contrasena)
        {
            MySqlConnection conexion = GestorBD.conectar(); //Conectamos a la base de datos
            try
            {
                string consulta = "SELECT COUNT(*) FROM administradores WHERE Usuario = @usuario AND Contrasenia = @contrasenia";

                MySqlCommand comandoSQL = new MySqlCommand(consulta, conexion);
                comandoSQL.Parameters.AddWithValue("@usuario", usuario); //Añadimos el parámetro de usuario
                comandoSQL.Parameters.AddWithValue("@contrasenia", contrasena); //Añadimos el parámetro de contraseña

                int count = Convert.ToInt32(comandoSQL.ExecuteScalar()); //Ejecutamos la consulta y obtenemos el número de filas que coinciden

                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar inicio de sesión" + ex.Message, "Error");
                return false; //Retornamos false en caso de error
            }
            finally
            {
                conexion.Close(); //Cerramos la conexión
            }
        }
    }
}