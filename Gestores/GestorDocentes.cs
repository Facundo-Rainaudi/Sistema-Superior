using MySql.Data.MySqlClient;
using SistemaSuperior.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaSuperior.Gestores
{
    internal class GestorDocentes
    {
        //Listas
        //--------------------------------------------------------------------------------------
        public List<Docentes> docentes = new List<Docentes>();
        public List<Carreras> carreras = new List<Carreras>();
        public List<Materias> materias = new List<Materias>();
        //--------------------------------------------------------------------------------------

        //Metodos
        //--------------------------------------------------------------------------------------
        public DataTable CargarGrillaDocentes()
        {
            string consulta = "SELECT Id_docente, DNI, Nombre, Apellido, Domicilio, Celular, Legajo FROM Docentes";

            using (var conexion = GestorBD.conectar())
            {
                using (var cmd = new MySqlCommand(consulta, conexion))
                {
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable datos_grilla = new DataTable(); //Creamos el DataTable para almacenar los datos
                        adapter.Fill(datos_grilla); //Llenamos el DataTable con los datos obtenidos de la consulta
                        return datos_grilla; //Devolvemos el DataTable con los datos
                    }
                }
            }
        }
        //--------------------------------------------------------------------------------------
        public List<Docentes> ActualizarGrillaDocentes()
        {
            docentes.Clear(); // Limpiamos la lista antes de llenarla nuevamente

            //Realizamos la consulta SQL para obtener los docentes
            string consulta = "SELECT Id_docente, DNI, Nombre, Apellido, Domicilio, Celular, Legajo, Genero, Estado_civil FROM Docentes";

            using (MySqlConnection conexion = GestorBD.conectar()) //Conectamos a la base de datos
            using (MySqlCommand cmd = new MySqlCommand(consulta, conexion)) //Creamos el comando SQL
            using (MySqlDataReader reader = cmd.ExecuteReader()) //Ejecutamos el comando y obtenemos el lector de datos
                {
                    while (reader.Read()) //Leemos los datos fila por fila
                    {
                        Docentes docente = new Docentes //Creamos un objeto Docente con los datos obtenidos
                        (
                            reader["Id_docente"] != DBNull.Value ? Convert.ToInt32(reader["Id_docente"]) : 0,
                            reader["DNI"] != DBNull.Value ? reader["DNI"].ToString() ?? "" : "",
                            reader["Nombre"] != DBNull.Value ? reader["Nombre"].ToString() ?? "" : "",
                            reader["Apellido"] != DBNull.Value ? reader["Apellido"].ToString() ?? "" : "",
                            reader["Domicilio"] != DBNull.Value ? reader["Domicilio"].ToString() ?? "" : "",
                            reader["Celular"] != DBNull.Value ? reader["Celular"].ToString() ?? "" : "",
                            reader["Legajo"] != DBNull.Value ? Convert.ToInt32(reader["Legajo"]) : 0,
                            reader["Genero"] != DBNull.Value ? reader["Genero"].ToString() ?? "" : "",
                            reader["Estado_civil"] != DBNull.Value ? reader["Estado_civil"].ToString() ?? "" : ""
                        );
                        docentes.Add(docente); //Agregamos un docente a la lista
                    }
                }
            return docentes; //Devolvemos la lista de docentes
        }
        //--------------------------------------------------------------------------------------
        public void AgregarDocentes(string nombre, string apellido, string dni, string genero, string domicilio, string celular, int legajo, string estadoCivil)
        {
            //Realizamos la consulta SQL para insertar un nuevo docente
            string consulta = "INSERT INTO Docentes (DNI, Nombre, Apellido, Domicilio, Celular, Legajo, Genero, Estado_civil) " +
                "VALUES (@dni, @nombre, @apellido, @domicilio, @celular, @legajo, @genero, @estadoCivil)";

            using (MySqlConnection conexion = GestorBD.conectar())
            {
                using (MySqlCommand comandoSQL = new MySqlCommand(consulta, conexion))
                {
                    comandoSQL.Parameters.AddWithValue("@nombre", nombre);
                    comandoSQL.Parameters.AddWithValue("@apellido", apellido);
                    comandoSQL.Parameters.AddWithValue("@dni", dni);
                    comandoSQL.Parameters.AddWithValue("@domicilio", domicilio);
                    comandoSQL.Parameters.AddWithValue("@celular", celular);
                    comandoSQL.Parameters.AddWithValue("@legajo", legajo);
                    comandoSQL.Parameters.AddWithValue("@genero", genero);
                    comandoSQL.Parameters.AddWithValue("@estadoCivil", estadoCivil);
                    
                    comandoSQL.ExecuteNonQuery(); //Ejecutamos la consulta
                }
            }

            System.Windows.Forms.MessageBox.Show("Docente agregado correctamente", "Atención", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information); //Mostramos un msj si se agrego correctamente
        }
        //--------------------------------------------------------------------------------------
        public DataTable buscarDocente(string texto)
        {
            DataTable filtrarDocente= new DataTable(); //Creamos el DataTable para almacenar los datos

            try
            {
                //Consulta para buscar el docente por DNI, Nombre, Apellido o Legajo.
                string consulta = "SELECT Id_docente, Nombre, Apellido, DNI, Legajo FROM Docentes WHERE DNI LIKE @texto " +
                "OR Nombre LIKE @texto OR Apellido LIKE @texto OR Legajo LIKE @texto";


                using (MySqlConnection conexion = GestorBD.conectar()) //Conectamos a la base de datos
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion)) //Creamos el comando SQL
                    {
                        cmd.Parameters.AddWithValue("@texto", "%" + texto + "%"); //Agregamos el parametro con los comodines para buscar en cualquier parte del texto

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd)) //Adaptador para llenar el DataTable
                        {
                            adapter.Fill(filtrarDocente); //Llenamos el DataTable con los datos obtenidos de la consulta
                        }
                    }
                }
                return filtrarDocente; //Devolvemos el DataTable con los datos
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al buscar Docente: {ex.Message}", "Atención", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error); //Mostramos un msj de error si no se pudo buscar el docente
                return filtrarDocente; //Devolvemos el DataTable vacio
            }
        }
        //--------------------------------------------------------------------------------------
        public Docentes? ObtenerDocentePorId(int idDocente)
        {
            Docentes? docente = null; //Inicializamos la variable docente como null

            using (MySqlConnection conexion = GestorBD.conectar()) //Usamos 'using' para asegurar que la conexión se cierre automáticamente
            {
                string consulta = "SELECT Id_docente, DNI, Nombre, Apellido, Domicilio, Celular, Legajo, Genero, Estado_civil " +
                    " FROM Docentes WHERE Id_docente = @id"; //Consulta para obtener el docente por ID

                using (MySqlCommand comandoSQL = new MySqlCommand(consulta, conexion)) //Usamos 'using' para asegurar que el comando se libere automáticamente
                {
                    comandoSQL.Parameters.AddWithValue("@id", idDocente); //Agregamos el parámetro

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(comandoSQL)) //Llenamos el DataTable
                    {
                        DataTable dobleClickDocente = new DataTable(); //Creamos el DataTable para almacenar los datos
                        adapter.Fill(dobleClickDocente); //Llenamos el DataTable con los datos obtenidos de la consulta

                        if (dobleClickDocente.Rows.Count > 0) //Verificamos que haya al menos una fila
                        {
                            DataRow row = dobleClickDocente.Rows[0]; //Obtenemos la primera fila

                            docente = new Docentes( //Creamos el objeto Docente con los datos obtenidos
                                row["Id_docente"] != DBNull.Value ? Convert.ToInt32(row["Id_docente"]) : 0,
                                row["DNI"] != DBNull.Value ? row["DNI"].ToString() ?? "" : "",
                                row["Nombre"] != DBNull.Value ? row["Nombre"].ToString() ?? "" : "",
                                row["Apellido"] != DBNull.Value ? row["Apellido"].ToString() ?? "" : "",
                                row["Domicilio"] != DBNull.Value ? row["Domicilio"].ToString() ?? "" : "",
                                row["Celular"] != DBNull.Value ? row["Celular"].ToString() ?? "" : "",
                                row["Legajo"] != DBNull.Value ? Convert.ToInt32(row["Legajo"]) : 0,
                                row["Genero"] != DBNull.Value ? row["Genero"].ToString() ?? "" : "",
                                row["Estado_civil"] != DBNull.Value ? row["Estado_civil"].ToString() ?? "" : "" 
                            );
                        }
                    }
                }
            }
            return docente; //Devolvemos el objeto Docente (o null si no se encontró)
        }
        //--------------------------------------------------------------------------------------
        public void ModificarDocentes(int id, string dni,  string nombre, string apellido, string domicilio, string celular, int legajo, string genero, string estadoCivil)
        {
            try
            {
                using (MySqlConnection conexion = GestorBD.conectar()) //Se abrirá y cerrará automáticamente
                {
                    string consulta = @"UPDATE Docentes
                                SET DNI = @dni, Nombre = @nombre, Apellido = @apellido, 
                                    Domicilio = @domicilio, Celular = @celular,
                                    Legajo = @legajo, Genero = @genero, Estado_civil = @estadoCivil
                                WHERE Id_docente = @id";

                    using (MySqlCommand comandoSQL = new MySqlCommand(consulta, conexion))
                    {
                        comandoSQL.Parameters.AddWithValue("@dni", dni);
                        comandoSQL.Parameters.AddWithValue("@nombre", nombre);
                        comandoSQL.Parameters.AddWithValue("@apellido", apellido);
                        comandoSQL.Parameters.AddWithValue("@domicilio", domicilio);
                        comandoSQL.Parameters.AddWithValue("@celular", celular);
                        comandoSQL.Parameters.AddWithValue("@legajo", legajo);
                        comandoSQL.Parameters.AddWithValue("@genero", genero);
                        comandoSQL.Parameters.AddWithValue("@estadoCivil", estadoCivil);
                        comandoSQL.Parameters.AddWithValue("@id", id);

                        comandoSQL.ExecuteNonQuery(); //Ejecuta la actualización
                    }
                }

                System.Windows.Forms.MessageBox.Show("Docente modificado correctamente", "Atención", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information); //Mostramos un msj si se modifico correctamente.
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al modificar el docente: {ex.Message}", "Atención", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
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
                            Carreras carrera = new Carreras
                            (
                                Convert.ToInt32(reader["Id_carrera"]),
                                reader["Codigo"].ToString(),
                                reader["Nombre"].ToString()
                            );
                            carreras.Add(carrera);
                        }
                    }
                }
            }
            return carreras; //Devolvemos la lista de carreras
        }
        //--------------------------------------------------------------------------------------
        public List<Materias> ObtenerMaterias(int idCarrera)
        {
            materias.Clear(); // Limpiamos la lista antes de llenarla nuevamente

            // Realizamos la consulta SQL para obtener las materias.
            // Aliaseamos "Año" como "Anio" para evitar problemas con la ñ en nombres de columna.
            string consulta = "SELECT Id_materia, Codigo, Nombre, `Año` AS Anio, Duracion, Id_docente FROM Materias WHERE Id_carrera = @idCarrera";

            using (MySqlConnection conexion = GestorBD.conectar())
            {
                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@idCarrera", idCarrera);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Materias materia = new Materias
                            (
                                reader["Id_materia"] != DBNull.Value ? Convert.ToInt32(reader["Id_materia"]) : 0,
                                reader["Codigo"] != DBNull.Value ? reader["Codigo"].ToString() ?? string.Empty : string.Empty,
                                reader["Nombre"] != DBNull.Value ? reader["Nombre"].ToString() ?? string.Empty : string.Empty,
                                reader["Anio"] != DBNull.Value ? reader["Anio"].ToString() ?? string.Empty : string.Empty,
                                reader["Duracion"] != DBNull.Value ? reader["Duracion"].ToString() ?? string.Empty : string.Empty
                            );
                            materias.Add(materia);
                        }
                    }
                }
            }
            return materias; //Devolvemos la lista de materias
        }
        //--------------------------------------------------------------------------------------
        // Devuelve el docente asignado a una materia 
        public Docentes? ObtenerDocentePorMateria(int idMateria)
        {
            Docentes? docente = null;

            string consulta = @"
                SELECT d.Id_docente, d.DNI, d.Nombre, d.Apellido, d.Domicilio, d.Celular, d.Legajo, d.Genero, d.Estado_civil
                FROM Materias m
                JOIN Docentes d ON m.Id_docente = d.Id_docente
                WHERE m.Id_materia = @idMateria
                LIMIT 1";

            using (MySqlConnection conexion = GestorBD.conectar())
            {
                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@idMateria", idMateria);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            docente = new Docentes(
                                reader["Id_docente"] != DBNull.Value ? Convert.ToInt32(reader["Id_docente"]) : 0,
                                reader["DNI"] != DBNull.Value ? reader["DNI"].ToString() ?? "" : "",
                                reader["Nombre"] != DBNull.Value ? reader["Nombre"].ToString() ?? "" : "",
                                reader["Apellido"] != DBNull.Value ? reader["Apellido"].ToString() ?? "" : "",
                                reader["Domicilio"] != DBNull.Value ? reader["Domicilio"].ToString() ?? "" : "",
                                reader["Celular"] != DBNull.Value ? reader["Celular"].ToString() ?? "" : "",
                                reader["Legajo"] != DBNull.Value ? Convert.ToInt32(reader["Legajo"]) : 0,
                                reader["Genero"] != DBNull.Value ? reader["Genero"].ToString() ?? "" : "",
                                reader["Estado_civil"] != DBNull.Value ? reader["Estado_civil"].ToString() ?? "" : ""
                            );
                        }
                    }
                }
            }

            return docente;
        }
        //--------------------------------------------------------------------------------------
        public List<Docentes> ObtenerDocentesPorCarrera(int idCarrera)
        {
            var resultado = new List<Docentes>();

            string consulta = @"
                SELECT DISTINCT d.Id_docente, d.DNI, d.Nombre, d.Apellido, d.Domicilio, d.Celular, d.Legajo, d.Genero, d.Estado_civil
                FROM Docentes d
                JOIN Materias m ON m.Id_docente = d.Id_docente
                WHERE m.Id_carrera = @idCarrera";

            using (MySqlConnection conexion = GestorBD.conectar())
            {
                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@idCarrera", idCarrera);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var docente = new Docentes(
                                reader["Id_docente"] != DBNull.Value ? Convert.ToInt32(reader["Id_docente"]) : 0,
                                reader["DNI"] != DBNull.Value ? reader["DNI"].ToString() ?? string.Empty : string.Empty,
                                reader["Nombre"] != DBNull.Value ? reader["Nombre"].ToString() ?? string.Empty : string.Empty,
                                reader["Apellido"] != DBNull.Value ? reader["Apellido"].ToString() ?? string.Empty : string.Empty,
                                reader["Domicilio"] != DBNull.Value ? reader["Domicilio"].ToString() ?? string.Empty : string.Empty,
                                reader["Celular"] != DBNull.Value ? reader["Celular"].ToString() ?? string.Empty : string.Empty,
                                reader["Legajo"] != DBNull.Value ? Convert.ToInt32(reader["Legajo"]) : 0,
                                reader["Genero"] != DBNull.Value ? reader["Genero"].ToString() ?? string.Empty : string.Empty,
                                reader["Estado_civil"] != DBNull.Value ? reader["Estado_civil"].ToString() ?? string.Empty : string.Empty
                            );
                            resultado.Add(docente);
                        }
                    }
                }
            }

            return resultado;
        }
        //--------------------------------------------------------------------------------------
        public List<Carreras> ObtenerCarrerasPorDocente(int idDocente)
        {
            var carrerasDocente = new List<Carreras>();

            string consulta = @"
                SELECT c.Id_carrera, c.Codigo, c.Nombre
                FROM Carreras c
                INNER JOIN DocentesCarreras dc ON c.Id_carrera = dc.Id_carrera
                WHERE dc.Id_docente = @idDocente";

            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idDocente", idDocente);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Carreras carrera = new Carreras(
                                    Convert.ToInt32(reader["Id_carrera"]),
                                    reader["Codigo"]?.ToString() ?? string.Empty,
                                    reader["Nombre"]?.ToString() ?? string.Empty
                                );
                                carrerasDocente.Add(carrera);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener carreras del docente: {ex.Message}", "Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }

            return carrerasDocente;
        }
        //--------------------------------------------------------------------------------------
        public void AsignarCarreraADocente(int idDocente, int idCarrera)
        {
            try
            {
                string consulta = "INSERT INTO DocentesCarreras (Id_docente, Id_carrera) VALUES (@idDocente, @idCarrera)";

                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idDocente", idDocente);
                        cmd.Parameters.AddWithValue("@idCarrera", idCarrera);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062) // Duplicate entry
            {
                System.Windows.Forms.MessageBox.Show("El docente ya está asignado a esta carrera.", "Atención", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al asignar carrera: {ex.Message}", "Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }
        //--------------------------------------------------------------------------------------
        public void EliminarCarreraDeDocente(int idDocente, int idCarrera)
        {
            try
            {
                string consulta = "DELETE FROM DocentesCarreras WHERE Id_docente = @idDocente AND Id_carrera = @idCarrera";

                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idDocente", idDocente);
                        cmd.Parameters.AddWithValue("@idCarrera", idCarrera);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al eliminar carrera del docente: {ex.Message}", "Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }
        //--------------------------------------------------------------------------------------
        public int ContarDocentes()
        {
            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM Docentes", conexion))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show($"Error al contar docentes: {ex.Message}", "Error"); return 0; }
        }
        //--------------------------------------------------------------------------------------
    }
}