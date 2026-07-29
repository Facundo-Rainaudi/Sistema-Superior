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
        public List<Docentes> docentes = new List<Docentes>();
        //--------------------------------------------------------------------------------------
        public DataTable CargarGrillaMaterias()
        {
            DataTable datos_grilla = new DataTable();

            using (MySqlConnection conexion = GestorBD.conectar())
            using (MySqlCommand comandoSQL = new MySqlCommand("SELECT m.Id_materia, m.Nombre, m.Año, m.Duracion, c.Codigo AS CodigoCarrera, " +
                "CONCAT(d.Nombre, ' ', d.Apellido) AS DocenteTitular " +
                "FROM Materias m " +
                "LEFT JOIN Carreras c ON m.Id_carrera = c.Id_carrera " +
                "LEFT JOIN Docentes d ON m.Id_docente = d.Id_docente", conexion))
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(comandoSQL))
            {
                adapter.Fill(datos_grilla);
            }

            return datos_grilla;
        }
        //--------------------------------------------------------------------------------------
        public DataTable buscarMateria(string texto)
        {
            DataTable filtrarMateria= new DataTable();

            try
            {
                string consulta = "SELECT m.Id_materia, m.Nombre, m.Año, m.Duracion, c.Codigo AS CodigoCarrera, " +
                                "CONCAT(d.Nombre, ' ', d.Apellido) AS DocenteTitular " +
                                "FROM Materias m " +
                                "LEFT JOIN Carreras c ON m.Id_carrera = c.Id_carrera " +
                                "LEFT JOIN Docentes d ON m.Id_docente = d.Id_docente " +
                                "WHERE m.Nombre LIKE @texto OR m.Año LIKE @texto OR c.Codigo LIKE @texto";


                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(filtrarMateria);
                        }
                    }
                }
                return filtrarMateria;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar Materia: {ex.Message}");
                return filtrarMateria;
            }
        }
        //--------------------------------------------------------------------------------------
        public void AgregarMaterias(string codigo, string nombre, string anio, string duracion, int idCarrera, int? idDocente)
        {
            string consulta = "INSERT INTO Materias (Codigo, Nombre, Año, Duracion, Id_carrera, Id_docente) " +
                "VALUES (@codigo, @nombre, @anio, @duracion, @idCarrera, @idDocente)";

            using (MySqlConnection conexion = GestorBD.conectar())
            {
                using (MySqlCommand comandoSQL = new MySqlCommand(consulta, conexion))
                {
                    comandoSQL.Parameters.AddWithValue("@codigo", codigo);
                    comandoSQL.Parameters.AddWithValue("@nombre", nombre);
                    comandoSQL.Parameters.AddWithValue("@anio", anio);
                    comandoSQL.Parameters.AddWithValue("@duracion", duracion);
                    comandoSQL.Parameters.AddWithValue("@idCarrera", idCarrera);
                    comandoSQL.Parameters.AddWithValue("@idDocente", (object)idDocente ?? DBNull.Value);

                    comandoSQL.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Materia agregada correctamente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        //--------------------------------------------------------------------------------------
        public void VincularDocenteMateria(int idMateria, int? idDocente)
        {
            try
            {
                string consulta = "UPDATE Materias SET Id_docente = @idDocente WHERE Id_materia = @idMateria";

                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand comandoSQL = new MySqlCommand(consulta, conexion))
                    {
                        comandoSQL.Parameters.AddWithValue("@idMateria", idMateria);
                        comandoSQL.Parameters.AddWithValue("@idDocente", (object)idDocente ?? DBNull.Value);

                        comandoSQL.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Docente vinculado a la materia correctamente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al vincular docente: {ex.Message}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //--------------------------------------------------------------------------------------
        public List<Docentes> ObtenerDocentesPorCarrera(int idCarrera)
        {
            docentes.Clear();

            string consulta = @"
                SELECT DISTINCT d.Id_docente, d.DNI, d.Nombre, d.Apellido, d.Domicilio, d.Celular, d.Legajo, d.Genero, d.Estado_civil
                FROM Docentes d
                JOIN Materias m ON m.Id_docente = d.Id_docente
                WHERE m.Id_carrera = @idCarrera
                UNION
                SELECT d.Id_docente, d.DNI, d.Nombre, d.Apellido, d.Domicilio, d.Celular, d.Legajo, d.Genero, d.Estado_civil
                FROM Docentes d
                WHERE d.Id_docente NOT IN (SELECT Id_docente FROM Materias WHERE Id_carrera = @idCarrera AND Id_docente IS NOT NULL)";

            using (MySqlConnection conexion = GestorBD.conectar())
            {
                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@idCarrera", idCarrera);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Docentes docente = new Docentes(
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
                            docentes.Add(docente);
                        }
                    }
                }
            }
            return docentes;
        }
        //--------------------------------------------------------------------------------------
        public List<Carreras> ObtenerCarreras()
        {
            carreras.Clear();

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
            return carreras;
        }
        //--------------------------------------------------------------------------------------
        public Materias? ObtenerMateriaPorId(int idMateria)
        {
            Materias? materia = null;

            string consulta = "SELECT Id_materia, Codigo, Nombre, `Año` AS Anio, Duracion, Id_carrera, Id_docente FROM Materias WHERE Id_materia = @idMateria";

            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idMateria", idMateria);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                materia = new Materias(
                                    reader["Id_materia"] != DBNull.Value ? Convert.ToInt32(reader["Id_materia"]) : 0,
                                    reader["Codigo"] != DBNull.Value ? reader["Codigo"].ToString() ?? "" : "",
                                    reader["Nombre"] != DBNull.Value ? reader["Nombre"].ToString() ?? "" : "",
                                    reader["Anio"] != DBNull.Value ? reader["Anio"].ToString() ?? "" : "",
                                    reader["Duracion"] != DBNull.Value ? reader["Duracion"].ToString() ?? "" : ""
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener materia: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return materia;
        }
        //--------------------------------------------------------------------------------------
        public void ModificarMateria(int idMateria, string codigo, string nombre, string anio, string duracion, int idCarrera, int? idDocente)
        {
            try
            {
                string consulta = @"UPDATE Materias 
                    SET Codigo = @codigo, Nombre = @nombre, Año = @anio, Duracion = @duracion, 
                        Id_carrera = @idCarrera, Id_docente = @idDocente 
                    WHERE Id_materia = @idMateria";

                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand comandoSQL = new MySqlCommand(consulta, conexion))
                    {
                        comandoSQL.Parameters.AddWithValue("@idMateria", idMateria);
                        comandoSQL.Parameters.AddWithValue("@codigo", codigo);
                        comandoSQL.Parameters.AddWithValue("@nombre", nombre);
                        comandoSQL.Parameters.AddWithValue("@anio", anio);
                        comandoSQL.Parameters.AddWithValue("@duracion", duracion);
                        comandoSQL.Parameters.AddWithValue("@idCarrera", idCarrera);
                        comandoSQL.Parameters.AddWithValue("@idDocente", (object)idDocente ?? DBNull.Value);

                        comandoSQL.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Materia modificada correctamente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar materia: {ex.Message}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //--------------------------------------------------------------------------------------
        public int ContarMaterias()
        {
            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM Materias", conexion))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show($"Error al contar materias: {ex.Message}", "Error"); return 0; }
        }
        //--------------------------------------------------------------------------------------
        public bool ExisteCodigo(string codigo)
        {
            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM Materias WHERE Codigo = @codigo", conexion))
                    {
                        cmd.Parameters.AddWithValue("@codigo", codigo);
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show($"Error al verificar código: {ex.Message}", "Error"); return false; }
        }
        //--------------------------------------------------------------------------------------
    }
}