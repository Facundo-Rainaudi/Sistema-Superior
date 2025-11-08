using MySql.Data.MySqlClient;
using SistemaSuperior.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace SistemaSuperior.Gestores
{
    internal class GestorInscripcion
    {
        //--------------------------------------------------------------------------------------
        public DataTable ObtenerAlumnosPorMateria(int idMateria)
        {
            DataTable alumnos = new DataTable();

            string consulta = @"
                SELECT a.Id_alumno, a.DNI, a.Nombre, a.Apellido, i.Id_inscripcion,
                       i.PrimerParcial, i.SegundoParcial, i.TercerParcial, i.IEFI,
                       i.PrimerRecuperatorio, i.SegundoRecuperatorio, i.NotaFinal
                FROM Inscripcion i
                INNER JOIN Alumnos a ON i.Id_alumno = a.Id_alumno
                WHERE i.Id_materia = @idMateria";

            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idMateria", idMateria);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(alumnos); //Llenamos el DataTable con los datos obtenidos de la consulta
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener alumnos por materia: {ex.Message}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return alumnos; //Devolvemos el DataTable con los alumnos y sus notas
        }
        //--------------------------------------------------------------------------------------
        public DataTable BuscarAlumnos(string texto)
        {
            DataTable alumnos = new DataTable();
                
            if (string.IsNullOrWhiteSpace(texto))
            {
                return alumnos; //Devuelve tabla vacía si el texto está vacío o solo espacios
            }

            string consulta = @"
                SELECT a.Id_alumno, a.DNI, a.Nombre, a.Apellido, i.Id_inscripcion,
                       i.PrimerParcial, i.SegundoParcial, i.TercerParcial, i.IEFI,
                       i.PrimerRecuperatorio, i.SegundoRecuperatorio, i.NotaFinal
                FROM Inscripcion i
                INNER JOIN Alumnos a ON i.Id_alumno = a.Id_alumno
                WHERE a.Nombre LIKE @texto OR a.Apellido LIKE @texto OR a.DNI LIKE @texto
                ORDER BY a.Apellido, a.Nombre";

            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@texto", $"%{texto}%");

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd)) 
                        { 
                            adapter.Fill(alumnos); //Llenamos el DataTable con los datos obtenidos de la consulta
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar alumnos: {ex.Message}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return alumnos; //Devolvemos el DataTable con los alumnos encontrados
        }
        //--------------------------------------------------------------------------------------
        public bool GuardarNotasDetalles(List<Inscripcion> notas)
        {
            if (notas == null || notas.Count == 0) return false;

            string updateSql = @"
                UPDATE Inscripcion SET
                    PrimerParcial = @pp,
                    SegundoParcial = @sp,
                    TercerParcial = @tp,
                    IEFI = @iefi,
                    PrimerRecuperatorio = @r1,
                    SegundoRecuperatorio = @r2,
                    NotaFinal = @final
                WHERE Id_inscripcion = @idInscripcion";

            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (var transaction = conexion.BeginTransaction())
                    {
                        using (MySqlCommand cmd = new MySqlCommand(updateSql, conexion, transaction))
                        {
                            //Preparar parámetros (se reasignarán por fila)
                            cmd.Parameters.Add("@pp", MySqlDbType.Decimal);
                            cmd.Parameters.Add("@sp", MySqlDbType.Decimal);
                            cmd.Parameters.Add("@tp", MySqlDbType.Decimal);
                            cmd.Parameters.Add("@iefi", MySqlDbType.Decimal);
                            cmd.Parameters.Add("@r1", MySqlDbType.Decimal);
                            cmd.Parameters.Add("@r2", MySqlDbType.Decimal);
                            cmd.Parameters.Add("@final", MySqlDbType.Decimal);
                            cmd.Parameters.Add("@idInscripcion", MySqlDbType.Int32);

                            foreach (var n in notas)
                            {
                                if (n.IdInscripcion <= 0) continue; //Saltamos si no encuenta el Id_inscripcion válido

                                //Asignamos valores a los parámetros, manejando nullables
                                cmd.Parameters["@pp"].Value = !string.IsNullOrEmpty(n.Parcial1) ? (object)decimal.Parse(n.Parcial1) : DBNull.Value; 
                                cmd.Parameters["@sp"].Value = !string.IsNullOrEmpty(n.Parcial2) ? (object)decimal.Parse(n.Parcial2) : DBNull.Value;
                                cmd.Parameters["@tp"].Value = !string.IsNullOrEmpty(n.Parcial3) ? (object)decimal.Parse(n.Parcial3) : DBNull.Value;
                                cmd.Parameters["@iefi"].Value = !string.IsNullOrEmpty(n.IEFI) ? (object)decimal.Parse(n.IEFI) : DBNull.Value;
                                cmd.Parameters["@r1"].Value = !string.IsNullOrEmpty(n.Recup1) ? (object)decimal.Parse(n.Recup1) : DBNull.Value;
                                cmd.Parameters["@r2"].Value = !string.IsNullOrEmpty(n.Recup2) ? (object)decimal.Parse(n.Recup2) : DBNull.Value;
                                cmd.Parameters["@final"].Value = !string.IsNullOrEmpty(n.NotaFinal) ? (object)decimal.Parse(n.NotaFinal) : DBNull.Value;
                                cmd.Parameters["@idInscripcion"].Value = n.IdInscripcion;

                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit(); //Confirmamos la transacción si todo salió bien
                            return true; 
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar notas: {ex.Message}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        /*
         * En el metodo "GuardarNotasDetalles", utilizamos dos técnicas importantes para manejar valores nulos al actualizar las notas en la base de datos:
         * 1. Uso de DBNull.Value: Cuando un campo de nota es nulo o una cadena vacía, asignamos DBNull.Value al parámetro correspondiente en el comando SQL.
         * 2. Transacciones
         * 3. cmd.Parameters["@pp"].Value = !string.IsNullOrEmpty(n.Parcial1) ? (object)decimal.Parse(n.Parcial1) : DBNull.Value;
         * !string.IsNullOrEmpty(n.Parcial1) => verifica si la cadena no es nula ni vacía.
         * ? : => operador condicional que asigna el valor parseado si la condición es verdadera, o DBNull.Value si es falsa.
         */
    }
}