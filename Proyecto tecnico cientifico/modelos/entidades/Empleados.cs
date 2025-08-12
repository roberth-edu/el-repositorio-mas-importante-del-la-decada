using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace modelos.entidades
{
    public class Empleados
    {
        private string nombreEmpleado;
        private string rol;
        private int telefono;
        private string emailEmpleado;
        private string Contraseña;
        private DateTime inicio;
        private int idPersona;

        public string NombreEmpleado { get => nombreEmpleado; set => nombreEmpleado = value; }
        public int Telefono { get => telefono; set => telefono = value; }
        public string EmailEmpleado { get => emailEmpleado; set => emailEmpleado = value; }
        public string Contraseña1 { get => Contraseña; set => Contraseña = value; }
        public DateTime Inicio { get => inicio; set => inicio = value; }
        public int IdPersona { get => idPersona; set => idPersona = value; }
        public string Rol { get => rol; set => rol = value; }

        public static DataTable mostraEmpleado()
        {


            SqlConnection sqlConnection = conexion.conexion.conectaDatabase();
            string comando = @"select usuarios.idUsuario,nombreUsuario as nombre,nombreRol as rol, telefono, email, contraseña, fechaCreacion as contrato from Accesos_sistema
                             inner join 
                             usuarios on usuarios.idUsuario = Accesos_sistema.idUsuario
                             inner join
                             roles on roles.idRol = usuarios.idUsuario";

            SqlDataAdapter adapter = new SqlDataAdapter(comando, sqlConnection);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public bool insertarEmpleado()
        {
            SqlConnection sqlConnection = conexion.conexion.conectaDatabase();
            string insertRol = @"insert into roles(nombreRol) 
                                output inserted.idRol
                                values (@nombreRol)";

            SqlCommand sql = new SqlCommand(insertRol, sqlConnection);
            sql.Parameters.AddWithValue("@nombreRol", rol);
            var idRol = (int)sql.ExecuteScalar();


            string insertPersona = @"INSERT INTO usuarios (nombreUsuario, telefono, email, idRol) 
                                          OUTPUT INSERTED.idUsuario 
                                          VALUES (@nombre, @telefono, @email, @idRol)";

            using (SqlCommand cmd = new SqlCommand(insertPersona, sqlConnection))
            {
                cmd.Parameters.AddWithValue("@nombre", NombreEmpleado);
                cmd.Parameters.AddWithValue("@telefono", Telefono);
                cmd.Parameters.AddWithValue("@email", EmailEmpleado);
                cmd.Parameters.AddWithValue("idRol", idRol);
                idPersona = (int)cmd.ExecuteScalar();
            }

            // 2. Insertar accesos
            string insertAcceso = @"INSERT INTO Accesos_sistema ( contraseña, fechaCreacion, idUsuario)
                                        VALUES ( @contraseña, @fechaCreacion, @idUsuario)";

            using (SqlCommand cmd = new SqlCommand(insertAcceso, sqlConnection))
            {
                cmd.Parameters.AddWithValue("@contraseña", Contraseña1);
                cmd.Parameters.AddWithValue("@fechaCreacion", Inicio);
                cmd.Parameters.AddWithValue("@idUsuario", idPersona);

                if (cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }


        }
        public bool eliminarEmpleado()
        {
            SqlConnection sqlConnection = conexion.conexion.conectaDatabase();
            string comando = @"DELETE FROM Accesos_sistema WHERE idUsuario = @idUsuario;
                               DELETE FROM usuarios WHERE idUsuario = @idUsuario
                               delete from roles where idRol = @idUsuario;";

            SqlCommand sqlCommand = new SqlCommand(comando, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@idUsuario", idPersona);
            if (sqlCommand.ExecuteNonQuery() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public bool inicioDeSesion()
        {
            SqlConnection sqlConnection = conexion.conexion.conectaDatabase();
            // Verificar si la contraseña y el idUsuario coinciden
            //count sirve para contar el número de filas que coinciden con la consulta
            
            string comando = @"SELECT COUNT(*) FROM Accesos_sistema
                        inner join usuarios on usuarios.idUsuario = Accesos_sistema.idUsuario 
                        INNER JOIN roles ON usuarios.idRol = roles.idRol
                        WHERE contraseña = @contraseña 
                        AND usuarios.nombreUsuario = @nombre 
                        and roles.idRol = @rol";
            SqlCommand sqlCommand = new SqlCommand(comando, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@contraseña", Contraseña1);
            sqlCommand.Parameters.AddWithValue("@nombre", nombreEmpleado);
            sqlCommand.Parameters.AddWithValue("@rol", rol);
            int count = Convert.ToInt32(sqlCommand.ExecuteScalar());

            return count > 0;
        }

    }
}
