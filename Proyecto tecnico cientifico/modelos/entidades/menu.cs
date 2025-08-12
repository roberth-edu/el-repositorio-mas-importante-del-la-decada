using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Reflection;
using System.Windows.Forms;
using modelos.conexion;


namespace modelos.entidades
{
    public class menu
    {
        private string nombre;
        private float precio;
        private DateTime fechaCreacion;
        private int idItemMenu;

        public string Nombre { get => nombre; set => nombre = value; }
        public float Precio { get => precio; set => precio = value; }
        public DateTime FechaCreacion { get => fechaCreacion; set => fechaCreacion = value; }
        public int IdItemMenu { get => idItemMenu; set => idItemMenu = value; }

        public static DataTable CargarMenu()
        {
            SqlConnection connection = conexion.conexion.conectaDatabase();
            string comando = "select idItemMenu, nombreMenu, precioMenu, fechaInicio " +
                             "from itemMenus " +
                             "inner join itemMenu_precios on itemMenu_precios.idPrecio = itemMenus.idItemMenu";
            SqlDataAdapter ad = new SqlDataAdapter(comando, connection);
            DataTable table = new DataTable();
            ad.Fill(table);
            return table;
        }

        public bool InsertarMenu()
        {
            SqlConnection sqlConnection = conexion.conexion.conectaDatabase();
            string comando = @"DECLARE @idItemMenu int;
                        insert into itemMenus (nombreMenu) values (@nombre);
                        SET @idItemMenu = scope_identity();
                        insert into itemMenu_precios (precioMenu, fechaInicio) 
                        values (@precio, @fechaInicio);";
            SqlCommand cmd = new SqlCommand(comando, sqlConnection);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@precio", precio);
            cmd.Parameters.AddWithValue("@fechaInicio", fechaCreacion);

            if (cmd.ExecuteNonQuery() > 0)
            {
                return true;
            }
            else
            {
                return false;
            }   
        }

        public bool eliminarMenu()
        {
            using (SqlConnection sqlConnection = conexion.conexion.conectaDatabase())
            {
                string comando = @"DELETE FROM itemMenu_precios WHERE idPrecio = @idMenu;
                                 DELETE FROM itemMenus WHERE idItemMenu = @idMenu;";

                SqlCommand cmd = new SqlCommand(comando, sqlConnection);
                cmd.Parameters.AddWithValue("@idMenu", idItemMenu);

                try
                {
                    int result = cmd.ExecuteNonQuery();
                    return result > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                    return false;
                }
            }
            

        }



    }
}
