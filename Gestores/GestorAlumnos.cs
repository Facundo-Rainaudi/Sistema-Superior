using MySql.Data.MySqlClient;
using SistemaSuperior.Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaSuperior.Gestores
{
    internal class GestorAlumnos
    {
        //Listas
        //--------------------------------------------------------------------------------------
        public List<Alumnos> alumnos = new List<Alumnos>();
        public List<Carreras> carreras = new List<Carreras>();
        //--------------------------------------------------------------------------------------

        //Metodos
        //--------------------------------------------------------------------------------------
        public DataTable CargarGrillaAlumnos()
        {
            string consulta = "SELECT Id_alumno, DNI, Nombre, Apellido, Celular, Legajo FROM Alumnos";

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
        public List<Alumnos> ActualizarGrillaAlumnos()
        {
            alumnos.Clear(); // Limpiamos la lista antes de llenarla nuevamente

            //Realizamos la consulta SQL para obtener los alumnos
            string consulta = "SELECT Id_alumno, Nombre, Apellido, DNI, Genero, Domicilio, Celular, CP, Legajo, Fecha_ingreso, Email FROM Alumnos";

            using (MySqlConnection conexion = GestorBD.conectar()) //Conectamos a la base de datos
            using (MySqlCommand cmd = new MySqlCommand(consulta, conexion)) //Creamos el comando SQL
            using (MySqlDataReader reader = cmd.ExecuteReader()) //Ejecutamos el comando y obtenemos el lector de datos
                {
                    while (reader.Read()) //Leemos los datos fila por fila
                    {
                        Alumnos alumno = new Alumnos //Creamos un objeto Alumno con los datos obtenidos
                        (
                            Convert.ToInt32(reader["Id_alumno"]),
                            reader["Nombre"].ToString(),
                            reader["Apellido"].ToString(),
                            reader["DNI"].ToString(),
                            reader["Genero"].ToString(),
                            reader["Domicilio"].ToString(),
                            reader["Celular"].ToString(),
                            reader["CP"].ToString(),
                            reader["Legajo"].ToString(),
                            reader["Fecha_ingreso"].ToString(),
                            reader["Email"].ToString()
                        );
                        alumnos.Add(alumno); //Agregamos el alumno a la lista
                    }
                }
            return alumnos; //Devolvemos la lista de alumnos
        }
        //--------------------------------------------------------------------------------------
        public void AgregarAlumnos(string dni, string genero, string nombre, string apellido, string celular, string domicilio, string codigoPostal, string legajo, string fechaIngreso, string email)
        {
            //Realizamos la consulta SQL para insertar un nuevo alumno
            string consulta = "INSERT INTO Alumnos (DNI, Genero, Nombre, Apellido, Celular, Domicilio, CP, Legajo, Fecha_ingreso, Email) " +
                "VALUES (@dni, @genero, @nombre, @apellido, @celular, @domicilio, @cp, @legajo, @fecha_ingreso, @email)";

            using (MySqlConnection conexion = GestorBD.conectar())
            {
                using (MySqlCommand comandoSQL = new MySqlCommand(consulta, conexion))
                {
                    comandoSQL.Parameters.AddWithValue("@dni", dni);
                    comandoSQL.Parameters.AddWithValue("@genero", genero);
                    comandoSQL.Parameters.AddWithValue("@nombre", nombre);
                    comandoSQL.Parameters.AddWithValue("@apellido", apellido);
                    comandoSQL.Parameters.AddWithValue("@celular", celular);
                    comandoSQL.Parameters.AddWithValue("@domicilio", domicilio);
                    comandoSQL.Parameters.AddWithValue("@cp", codigoPostal);
                    comandoSQL.Parameters.AddWithValue("@legajo", legajo);
                    comandoSQL.Parameters.AddWithValue("@fecha_ingreso", fechaIngreso);
                    comandoSQL.Parameters.AddWithValue("@email", email);

                    comandoSQL.ExecuteNonQuery(); //Ejecutamos la consulta
                }
            }

            MessageBox.Show("Alumno agregado correctamente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information); //Mostramos un msj si se agrego correctamente
        }
        //--------------------------------------------------------------------------------------
        public Alumnos ObtenerAlumnoPorId(int idAlumno)
        {
            /*
             * El "?" significa q puede aceptar valores nulos
             * Es una caracteristica de C# 8.0 y versiones posteriores llamada "referencia anulable"
             */
            Alumnos? alumno = null; //Inicializamos la variable alumno como null

            using (MySqlConnection conexion = GestorBD.conectar()) //Usamos 'using' para asegurar que la conexión se cierre automáticamente
            {
                string consulta = "SELECT Id_alumno, Nombre, Apellido, DNI, Genero, Domicilio, Celular, CP, Legajo, Fecha_ingreso, " +
                    "Email FROM Alumnos WHERE Id_alumno = @id"; //Consulta para obtener el alumno por ID

                using (MySqlCommand comandoSQL = new MySqlCommand(consulta, conexion)) //Usamos 'using' para asegurar que el comando se libere automáticamente
                {
                    comandoSQL.Parameters.AddWithValue("@id", idAlumno); //Agregamos el parámetro

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(comandoSQL)) //Llenamos el DataTable
                    {
                        DataTable dobleClickAlumno = new DataTable(); //Creamos el DataTable para almacenar los datos
                        adapter.Fill(dobleClickAlumno); //Llenamos el DataTable con los datos obtenidos de la consulta

                        if (dobleClickAlumno.Rows.Count > 0) //Verificamos que haya al menos una fila
                        {
                            DataRow row = dobleClickAlumno.Rows[0]; //Obtenemos la primera fila

                            alumno = new Alumnos( //Creamos el objeto Alumno con los datos obtenidos
                                /*
                                 Si el campo no es nulo, conviértelo a string.
                                 Si es nulo (DBNull.Value), asigna un string vacío.
                                */
                                row["Id_alumno"] != DBNull.Value ? Convert.ToInt32(row["Id_alumno"]) : 0,
                                row["Nombre"] != DBNull.Value ? row["Nombre"].ToString() : "",
                                row["Apellido"] != DBNull.Value ? row["Apellido"].ToString() : "",
                                row["DNI"] != DBNull.Value ? row["DNI"].ToString() : "",
                                row["Genero"] != DBNull.Value ? row["Genero"].ToString() : "",
                                row["Domicilio"] != DBNull.Value ? row["Domicilio"].ToString() : "",
                                row["Celular"] != DBNull.Value ? row["Celular"].ToString() : "",
                                row["CP"] != DBNull.Value ? row["CP"].ToString() : "",
                                row["Legajo"] != DBNull.Value ? row["Legajo"].ToString() : "",
                                row["Fecha_ingreso"] != DBNull.Value ? row["Fecha_ingreso"].ToString() : "",
                                row["Email"] != DBNull.Value ? row["Email"].ToString() : ""
                            );
                        }
                    }
                }
            }
            return alumno; //Devolvemos el objeto Alumno (o null si no se encontró)
        }
        //--------------------------------------------------------------------------------------
        public List<Alumnos> ObtenerAlumno()
        {
            alumnos.Clear(); // Limpiamos la lista antes de llenarla nuevamente

            //Realizamos la consulta SQL para obtener los alumnos
            string consulta = "SELECT Id_alumno, nombre, apellido, dni, genero, domicilio, celular, cp, legajo, fecha_ingreso, email " +
                           "FROM alumnos";

            using (MySqlConnection conexion = GestorBD.conectar())
            {
                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Alumnos alumno = new Alumnos
                            (
                                Convert.ToInt32(reader["Id_alumno"]),
                                reader["nombre"].ToString(),
                                reader["apellido"].ToString(),
                                reader["dni"].ToString(),
                                reader["genero"].ToString(),
                                reader["domicilio"].ToString(),
                                reader["celular"].ToString(),
                                reader["cp"].ToString(),
                                reader["legajo"].ToString(),
                                reader["fecha_ingreso"].ToString(),
                                reader["email"].ToString()
                            );
                            alumnos.Add(alumno); //Agregamos el alumno a la lista
                        }
                    }
                }
            }

            return alumnos; //Devolvemos la lista de alumnos
        }
        //--------------------------------------------------------------------------------------
        public List<Carreras> ObtenerCarreras()
        {
            carreras.Clear(); // Limpiamos la lista antes de llenarla nuevamente

            //Realizamos la consulta SQL para obtener las carreras
            string consulta = "SELECT Id_carrera, Codigo, Nombre FROM Carreras";

            using(MySqlConnection conexion = GestorBD.conectar())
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
        public DataTable buscarAlumno(string texto)
        {
            DataTable filtrarAlumno = new DataTable(); //Creamos el DataTable para almacenar los datos

            try
            {
                //Consulta para buscar el alumno por DNI, Nombre, Apellido o Legajo.
                string consulta = "SELECT Id_alumno, Nombre, Apellido, DNI, Legajo FROM Alumnos WHERE DNI LIKE @texto " +
                "OR Nombre LIKE @texto OR Apellido LIKE @texto OR Legajo LIKE @texto";


                using (MySqlConnection conexion = GestorBD.conectar()) //Conectamos a la base de datos
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion)) //Creamos el comando SQL
                    {
                        cmd.Parameters.AddWithValue("@texto", "%" + texto + "%"); //Agregamos el parametro con los comodines para buscar en cualquier parte del texto

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd)) //Adaptador para llenar el DataTable
                        {
                            adapter.Fill(filtrarAlumno); //Llenamos el DataTable con los datos obtenidos de la consulta
                        }
                    }
                }
                return filtrarAlumno; //Devolvemos el DataTable con los datos
            }
            catch (Exception ex)
            { 
                MessageBox.Show($"Error al buscar alumno: {ex.Message}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error); //Mostramos un msj de error si no se pudo buscar el alumno
                return filtrarAlumno; //Devolvemos el DataTable vacio
            }
        }
        //--------------------------------------------------------------------------------------
        public DataTable ObtenerMateriasPorCarreraYAnio(int idCarrera, int anio)
        {
            DataTable materias = new DataTable(); //Creamos el DataTable para almacenar las materias

            //Realizamos la consulta SQL para obtener las materias por carrera y año
            string consulta = "SELECT Id_materia, Nombre, Año, Duracion FROM Materias WHERE Id_carrera = @idCarrera AND Año = @anio";

            using (MySqlConnection conexion = GestorBD.conectar()) //Conectamos a la base de datos
            {
                using (MySqlCommand cmd = new MySqlCommand(consulta, conexion)) //Creamos el comando SQL
                {
                    cmd.Parameters.AddWithValue("@idCarrera", idCarrera);
                    cmd.Parameters.AddWithValue("@anio", anio);
                    
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd)) //Adaptamos para llenar el DataTable
                    {
                        adapter.Fill(materias); //Llenamos el DataTable con los datos obtenidos de la consulta
                    }
                }
            }
            return materias; //Devolvemos el DataTable con las materias
        }
        //--------------------------------------------------------------------------------------
        public bool GuardarInscripcion(int idAlumno, string fechaInscripcion, List<int> materias)
        {
            if (materias == null || materias.Count == 0) return false;

            string consulta = @"
            INSERT INTO Inscripcion 
                (Id_alumno, Id_materia, Fecha_inscripcion,
                 PrimerParcial, SegundoParcial, TercerParcial, IEFI,
                 PrimerRecuperatorio, SegundoRecuperatorio, NotaFinal)
            VALUES
                (@idAlumno, @idMateria, @fechaInscripcion,
                 @pp, @sp, @tp, @iefi, @r1, @r2, @final)";

            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        // Preparar parámetros (se reasignarán por materia)
                        cmd.Parameters.Add("@idAlumno", MySqlDbType.Int32);
                        cmd.Parameters.Add("@idMateria", MySqlDbType.Int32);
                        cmd.Parameters.Add("@fechaInscripcion", MySqlDbType.VarChar);
                        cmd.Parameters.Add("@pp", MySqlDbType.Decimal);
                        cmd.Parameters.Add("@sp", MySqlDbType.Decimal);
                        cmd.Parameters.Add("@tp", MySqlDbType.Decimal);
                        cmd.Parameters.Add("@iefi", MySqlDbType.Decimal);
                        cmd.Parameters.Add("@r1", MySqlDbType.Decimal);
                        cmd.Parameters.Add("@r2", MySqlDbType.Decimal);
                        cmd.Parameters.Add("@final", MySqlDbType.Decimal);

                        foreach (int idMateria in materias)
                        {
                            cmd.Parameters["@idAlumno"].Value = idAlumno;
                            cmd.Parameters["@idMateria"].Value = idMateria;
                            cmd.Parameters["@fechaInscripcion"].Value = fechaInscripcion;

                            // Asignar NULL para las notas por defecto. Si tus columnas son NOT NULL.
                            cmd.Parameters["@pp"].Value = DBNull.Value;
                            cmd.Parameters["@sp"].Value = DBNull.Value;
                            cmd.Parameters["@tp"].Value = DBNull.Value;
                            cmd.Parameters["@iefi"].Value = DBNull.Value;
                            cmd.Parameters["@r1"].Value = DBNull.Value;
                            cmd.Parameters["@r2"].Value = DBNull.Value;
                            cmd.Parameters["@final"].Value = DBNull.Value;

                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Inscripción guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar inscripción: {ex.Message}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        //--------------------------------------------------------------------------------------
        public void ModificarAlumnos(int id, string dni, string genero, string nombre, string apellido, string celular, string domicilio, string codigoPostal, string legajo, string fechaIngreso, string email)
        {
            try
            {
                using (MySqlConnection conexion = GestorBD.conectar()) //Se abrirá y cerrará automáticamente
                {
                    string consulta = @"UPDATE Alumnos 
                                SET DNI = @dni, Genero = @genero, Nombre = @nombre, Apellido = @apellido, 
                                    Celular = @celular, Domicilio = @domicilio, CP = @cp, 
                                    Legajo = @legajo, Fecha_ingreso = @fecha_ingreso, Email = @email 
                                WHERE Id_alumno = @id";

                    using (MySqlCommand comandoSQL = new MySqlCommand(consulta, conexion))
                    {
                        comandoSQL.Parameters.AddWithValue("@dni", dni);
                        comandoSQL.Parameters.AddWithValue("@genero", genero);
                        comandoSQL.Parameters.AddWithValue("@nombre", nombre);
                        comandoSQL.Parameters.AddWithValue("@apellido", apellido);
                        comandoSQL.Parameters.AddWithValue("@celular", celular);
                        comandoSQL.Parameters.AddWithValue("@domicilio", domicilio);
                        comandoSQL.Parameters.AddWithValue("@cp", codigoPostal);
                        comandoSQL.Parameters.AddWithValue("@legajo", legajo);
                        comandoSQL.Parameters.AddWithValue("@fecha_ingreso", fechaIngreso);
                        comandoSQL.Parameters.AddWithValue("@email", email);
                        comandoSQL.Parameters.AddWithValue("@id", id);

                        comandoSQL.ExecuteNonQuery(); //Ejecuta la actualización
                    }
                }

                MessageBox.Show("Alumno modificado correctamente", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information); //Mostramos un msj si se modifico correctamente.
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar el alumno: {ex.Message}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //--------------------------------------------------------------------------------------
        public DataTable MostrarMateriasHistorialAlumno(int idAlumno)
        {
            DataTable historial = new DataTable();

            // Devolvemos materia, fecha, año, notas y datos de la carrera (id y código) para rellenar labels y el dgv
            string consulta = @"
                SELECT 
                    m.Id_materia AS IdMateria,
                    m.Nombre AS Materia,
                    m.Año AS Año,
                    i.Fecha_inscripcion AS FechaInscripcion,
                    i.PrimerParcial AS PrimerParcial,
                    i.SegundoParcial AS SegundoParcial,
                    i.TercerParcial AS TercerParcial,
                    i.IEFI AS IEFI,
                    i.PrimerRecuperatorio AS PrimerRecuperatorio,
                    i.SegundoRecuperatorio AS SegundoRecuperatorio,
                    i.NotaFinal AS NotaFinal,
                    c.Id_carrera AS IdCarrera,
                    c.Nombre AS Carrera,
                    c.Codigo AS Codigo
                FROM Inscripcion i
                LEFT JOIN Materias m ON i.Id_materia = m.Id_materia
                LEFT JOIN Carreras c ON m.Id_carrera = c.Id_carrera
                WHERE i.Id_alumno = @idAlumno
                ORDER BY m.Año, m.Nombre";

            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idAlumno", idAlumno);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(historial);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar historial del alumno: {ex.Message}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return historial;
        }
        //--------------------------------------------------------------------------------------
        public int ContarAlumnos()
        {
            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM Alumnos", conexion))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show($"Error al contar alumnos: {ex.Message}", "Error"); return 0; }
        }
        //--------------------------------------------------------------------------------------
        public void EliminarAlumno(int idAlumno)
        {
            try
            {
                using (MySqlConnection conexion = GestorBD.conectar())
                {
                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM Alumnos WHERE Id_alumno = @id", conexion))
                    {
                        cmd.Parameters.AddWithValue("@id", idAlumno);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show($"Error al eliminar alumno: {ex.Message}", "Error"); }
        }
        //--------------------------------------------------------------------------------------
    }
}