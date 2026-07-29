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
            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                using (MySqlCommand comandoSQL = new MySqlCommand(
                    "SELECT COUNT(*) FROM administradores WHERE BINARY Usuario = @usuario AND BINARY Contrasenia = @contrasenia", conexion))
                {
                    comandoSQL.Parameters.AddWithValue("@usuario", usuario);
                    comandoSQL.Parameters.AddWithValue("@contrasenia", contrasena);

                    int count = Convert.ToInt32(comandoSQL.ExecuteScalar());
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar inicio de sesión: " + ex.Message, "Error");
                return false;
            }
        }
    }
}