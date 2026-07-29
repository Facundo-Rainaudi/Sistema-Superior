using MySql.Data.MySqlClient;
using SistemaSuperior.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace SistemaSuperior.Gestores
{
    internal class GestorExamenes
    {
        //--------------------------------------------------------------------------------------
        public DataTable CargarGrillaMesas()
        {
            string consulta = @"
                SELECT me.Id_mesa, m.Nombre AS Materia, me.Llamado, me.Fecha_examen,
                       CONCAT(dt.Nombre, ' ', dt.Apellido) AS DocenteTitular,
                       CONCAT(da1.Nombre, ' ', da1.Apellido) AS DocenteAcomp1,
                       CONCAT(da2.Nombre, ' ', da2.Apellido) AS DocenteAcomp2
                FROM MesasExamen me
                INNER JOIN Materias m ON me.Id_materia = m.Id_materia
                INNER JOIN Docentes dt ON me.Id_docente_titular = dt.Id_docente
                LEFT JOIN Docentes da1 ON me.Id_docente_acomp1 = da1.Id_docente
                LEFT JOIN Docentes da2 ON me.Id_docente_acomp2 = da2.Id_docente
                ORDER BY me.Fecha_examen DESC";

            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable datos = new DataTable();
                            adapter.Fill(datos);
                            return datos;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar mesas de examen: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }
        //--------------------------------------------------------------------------------------
        public void CrearMesa(int idMateria, int idDocenteTitular, int? idDocenteAcomp1, int? idDocenteAcomp2, int llamado, string fechaExamen)
        {
            string consulta = @"
                INSERT INTO MesasExamen 
                    (Id_materia, Id_docente_titular, Id_docente_acomp1, Id_docente_acomp2, Llamado, Fecha_examen)
                VALUES 
                    (@idMateria, @idDocenteTitular, @idDocenteAcomp1, @idDocenteAcomp2, @llamado, @fechaExamen)";

            using (MySqlConnection conexion = GestorBD.conectar())
            {
                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@idMateria", idMateria);
                    cmd.Parameters.AddWithValue("@idDocenteTitular", idDocenteTitular);
                    cmd.Parameters.AddWithValue("@idDocenteAcomp1", (object)idDocenteAcomp1 ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@idDocenteAcomp2", (object)idDocenteAcomp2 ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@llamado", llamado);
                    cmd.Parameters.AddWithValue("@fechaExamen", fechaExamen);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Mesa de examen creada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        //--------------------------------------------------------------------------------------
        public void EliminarMesa(int idMesa)
        {
            string consulta = "DELETE FROM MesasExamen WHERE Id_mesa = @idMesa";

            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idMesa", idMesa);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Mesa de examen eliminada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar mesa de examen: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //--------------------------------------------------------------------------------------
        public DataTable buscarExamen(string texto)
        {
            DataTable filtrarExamen = new DataTable();

            string consulta = @"
                SELECT me.Id_mesa, m.Nombre AS Materia, me.Llamado, me.Fecha_examen,
                       CONCAT(dt.Nombre, ' ', dt.Apellido) AS DocenteTitular,
                       CONCAT(da1.Nombre, ' ', da1.Apellido) AS DocenteAcomp1,
                       CONCAT(da2.Nombre, ' ', da2.Apellido) AS DocenteAcomp2
                FROM MesasExamen me
                INNER JOIN Materias m ON me.Id_materia = m.Id_materia
                INNER JOIN Docentes dt ON me.Id_docente_titular = dt.Id_docente
                LEFT JOIN Docentes da1 ON me.Id_docente_acomp1 = da1.Id_docente
                LEFT JOIN Docentes da2 ON me.Id_docente_acomp2 = da2.Id_docente
                WHERE m.Nombre LIKE @texto OR me.Llamado LIKE @texto 
                   OR dt.Nombre LIKE @texto OR dt.Apellido LIKE @texto
                   OR da1.Nombre LIKE @texto OR da1.Apellido LIKE @texto
                   OR da2.Nombre LIKE @texto OR da2.Apellido LIKE @texto
                ORDER BY me.Fecha_examen DESC";

            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(filtrarExamen);
                        }
                    }
                }
                return filtrarExamen;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar examen: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return filtrarExamen;
            }
        }
        //--------------------------------------------------------------------------------------
        public MesasExamen? ObtenerMesaPorId(int idMesa)
        {
            string consulta = @"
                SELECT Id_mesa, Id_materia, Id_docente_titular, Id_docente_acomp1, Id_docente_acomp2, Llamado, Fecha_examen
                FROM MesasExamen 
                WHERE Id_mesa = @idMesa";

            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idMesa", idMesa);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new MesasExamen(
                                    reader.GetInt32("Id_mesa"),
                                    reader.GetInt32("Id_materia"),
                                    reader.GetInt32("Id_docente_titular"),
                                    reader.IsDBNull(reader.GetOrdinal("Id_docente_acomp1")) ? (int?)null : reader.GetInt32("Id_docente_acomp1"),
                                    reader.IsDBNull(reader.GetOrdinal("Id_docente_acomp2")) ? (int?)null : reader.GetInt32("Id_docente_acomp2"),
                                    reader.GetInt32("Llamado"),
                                    reader.GetString("Fecha_examen")
                                );
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener mesa: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        //--------------------------------------------------------------------------------------
        public void ModificarMesa(int idMesa, int idMateria, int idDocenteTitular, int? idDocenteAcomp1, int? idDocenteAcomp2, int llamado, string fechaExamen)
        {
            string consulta = @"
                UPDATE MesasExamen 
                SET Id_materia = @idMateria, Id_docente_titular = @idDocenteTitular, 
                    Id_docente_acomp1 = @idDocenteAcomp1, Id_docente_acomp2 = @idDocenteAcomp2, 
                    Llamado = @llamado, Fecha_examen = @fechaExamen
                WHERE Id_mesa = @idMesa";

            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idMesa", idMesa);
                        cmd.Parameters.AddWithValue("@idMateria", idMateria);
                        cmd.Parameters.AddWithValue("@idDocenteTitular", idDocenteTitular);
                        cmd.Parameters.AddWithValue("@idDocenteAcomp1", (object)idDocenteAcomp1 ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@idDocenteAcomp2", (object)idDocenteAcomp2 ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@llamado", llamado);
                        cmd.Parameters.AddWithValue("@fechaExamen", fechaExamen);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Mesa de examen modificada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar mesa de examen: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //--------------------------------------------------------------------------------------
        public int ContarExamenes()
        {
            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM MesasExamen", conexion))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show($"Error al contar exámenes: {ex.Message}", "Error"); return 0; }
        }
        //--------------------------------------------------------------------------------------
    }
}
