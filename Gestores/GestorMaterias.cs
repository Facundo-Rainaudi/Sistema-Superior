using MySql.Data.MySqlClient;
using SistemaSuperior.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace SistemaSuperior.Gestores
{
    internal class GestorMaterias
    {
        public List<Carreras> carreras = new List<Carreras>();
        //--------------------------------------------------------------------------------------
        public DataTable CargarGrillaMaterias()
        {

            MySqlConnection conexion = GestorBD.conectar(); //Conectamos a la base de datos

            //Realizamos una consulta a la base de datos para obtener los datos
            MySqlCommand comandoSQL = new MySqlCommand("SELECT m.Id_materia, m.Nombre, m.Año, m.Duración, c.Codigo AS CodigoCarrera " +
                "FROM Materias m " +
                "LEFT JOIN Carreras c ON m.Id_carrera = c.Id_carrera", conexion);

            MySqlDataAdapter adapter = new MySqlDataAdapter(comandoSQL); //Adaptador para llenar el DataTable
            DataTable datos_grilla = new DataTable(); //Creamos el DataTable para almacenar los datos
            adapter.Fill(datos_grilla); //Llenamos el DataTable con los datos obtenidos de la consulta

            conexion.Close(); //Cerramos la conexion

            return datos_grilla; //Devolvemos el DataTable con los datos
        }
        //--------------------------------------------------------------------------------------
        public DataTable buscarMateria(string texto)
        {
            DataTable filtrarMateria= new DataTable(); //Creamos el DataTable para almacenar los datos

            try
            {
                string consulta = "SELECT m.Id_materia, m.Nombre, m.Año, m.Duración, c.Codigo AS CodigoCarrera " +
                                "FROM Materias m " +
                                "LEFT JOIN Carreras c ON m.Id_carrera = c.Id_carrera " +
                                "WHERE m.Nombre LIKE @texto OR m.Año LIKE @texto OR c.Codigo LIKE @texto"; //Consulta para buscar la materia por nombre, año y codigo de carrera.


                using (MySqlConnection conexion = GestorBD.conectar()) //Conectamos a la base de datos
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion)) //Creamos el comando SQL
                    {
                        cmd.Parameters.AddWithValue("@texto", "%" + texto + "%"); //Agregamos el parametro con los comodines para buscar en cualquier parte del texto
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd)) //Adaptador para llenar el DataTable
                        {
                            adapter.Fill(filtrarMateria); //Llenamos el DataTable con los datos obtenidos de la consulta
                        }
                    }
                }
                return filtrarMateria; //Devolvemos el DataTable con los datos
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar Materia: {ex.Message}"); //Mostramos un msj de error si no se pudo buscar la materia
                return filtrarMateria; //Devolvemos el DataTable vacio
            }
        }
        //--------------------------------------------------------------------------------------
        public void AgregarMaterias(string codigo, string nombre, string anio, string duracion, int idCarrera)
        {
            try
            {
                //Realizamos la consulta SQL para insertar un nuevo alumno
                string consulta = "INSERT INTO Materias (Codigo, Nombre, Año, Duración, Id_carrera) " +
                    "VALUES (@codigo, @nombre, @anio, @duracion, @idCarrera)";

                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand comandoSQL = new MySqlCommand(consulta, conexion))
                    {
                        comandoSQL.Parameters.AddWithValue("@codigo", codigo);
                        comandoSQL.Parameters.AddWithValue("@nombre", nombre);
                        comandoSQL.Parameters.AddWithValue("@anio", anio);
                        comandoSQL.Parameters.AddWithValue("@duracion", duracion);
                        comandoSQL.Parameters.AddWithValue("@idCarrera", idCarrera);

                        comandoSQL.ExecuteNonQuery(); //Ejecutamos la consulta
                    }
                }

                MessageBox.Show("Materia agregada correctamente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information); //Mostramos un msj si se agrego correctamente
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar materia: {ex.Message}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //--------------------------------------------------------------------------------------
        public List<Carreras> ObtenerCarreras()
        {
            carreras.Clear(); // Limpiamos la lista antes de llenarla nuevamente

            //Realizamos la consulta SQL para obtener las carreras
            string consulta = "SELECT Id_carrera, Codigo, Nombre FROM Carreras";

            using (MySqlConnection conexion = GestorBD.conectar())
            {
                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Carreras carrera = new Carreras(
                                Convert.ToInt32(reader["Id_carrera"]),
                                reader["Codigo"]?.ToString() ?? string.Empty,
                                reader["Nombre"]?.ToString() ?? string.Empty
                            );
                            carreras.Add(carrera);
                        }
                    }
                }
            }
            return carreras; //Devolvemos la lista de carreras
        }
        //--------------------------------------------------------------------------------------

    }
}