using modelos.entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace modelos.conexion
{
    public class Inventario
    {
        private string nombreProducto;
        private int Cantidad;
        private float PrecioUnitario;
        private float Costo;
        private int idInventario;
        private string categoria;
        private DateTime fecha;


        public string NombreProducto { get => nombreProducto; set => nombreProducto = value; }
        public int Cantidad1 { get => Cantidad; set => Cantidad = value; }
        public float PrecioUnitario1 { get => PrecioUnitario; set => PrecioUnitario = value; }
        public float Costo1 { get => Costo; set => Costo = value; }
        public int IdInventario { get => idInventario; set => idInventario = value; }
        public string Categoria { get => categoria; set => categoria = value; }
        public DateTime Fecha { get => fecha; set => fecha = value; }

      
        public bool InsertarProducto()
        {
            try
            {
                SqlConnection sqlConnection = conexion.conectaDatabase();
                // declarar las llaves foraneas y principales para insertar
                string comando = @"declare @idProducto int; --llave primaria
                            declare @idCategoria int;
                            declare @idPrecio int;
                            declare @idCosto int;
       
                            -- Insertar producto primero (porque es el principal, y no quiero problemas con las llaves foraneas)
                            insert into productos (nombreProducto) values (@nombreProducto);
                            set @idProducto = scope_identity();
                            
                            -- Insertar categoría y obtener ID (porque no quiero problemas con las llaves foraneas, y porque me gusta complicarme la vida)
                            insert into categoria_productos (nombreCategoria) values (@categoria);
                            set @idCategoria = scope_identity();
                            
                            -- Insertar precio y obtener ID (esto es un dolor de cabeza, pero lo hago por amor al arte)
                            insert into precioUnitarios (precioUnitario) values (@precio);
                            set @idPrecio = scope_identity();
                            
                            -- Insertar costo y obtener ID (por que no me cambio de carrera)
                            insert into costoUnitarios (costoUnitario) values (@costo);
                            set @idCosto = scope_identity();
                            
                            -- Actualizar producto con las relaciones (casi me salen canas por esto)
                            update productos set 
                                idCategoria = @idCategoria,
                                idPrecioUnitario = @idPrecio,
                                idCostoUnitario = @idCosto
                            where idProducto = @idProducto;
                            
                            -- Insertar en inventario (aquí es donde todo cobra sentido)
                            insert into inventarios (idProducto, cantidadInventario, ultimaActualizacion) 
                            values (@idProducto, @cantidad, @ultimaActualizacion);";


                SqlCommand cmd = new SqlCommand(comando, sqlConnection);

                cmd.Parameters.AddWithValue("@NombreProducto", nombreProducto);
                cmd.Parameters.AddWithValue("@categoria", Categoria);
                cmd.Parameters.AddWithValue("@precio", PrecioUnitario);
                cmd.Parameters.AddWithValue("@costo", Costo);
                cmd.Parameters.AddWithValue("@cantidad", Cantidad);
                cmd.Parameters.AddWithValue("@ultimaActualizacion", fecha);
                if (cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }
                else
                {

                    return false;
                }

            }
            catch (Exception es)
            {

                MessageBox.Show("el error es" + es.Message);
                return false;
            }

        }
        public bool EliminarProducto()
        {
            using (SqlConnection sqlConnection = conexion.conectaDatabase())
            {
                string comando = @"delete from productos where idProducto = @id";

                SqlCommand cmd = new SqlCommand(comando, sqlConnection);
                cmd.Parameters.AddWithValue("@id", IdInventario);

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
        public static DataTable clasificar(string categoria)
        {
            try
            {
                SqlConnection connection = conexion.conectaDatabase();

                string comando = @"SELECT p.idProducto, p.nombreProducto, nombreCategoria, 
                           precioUnitario, costoUnitario, cantidadInventario
                           FROM productos p
                           JOIN categoria_productos cp ON p.idCategoria = cp.idCategoria
                           JOIN precioUnitarios pu ON p.idPrecioUnitario = pu.idPrecioUnitario
                           JOIN costoUnitarios cu ON p.idCostoUnitario = cu.idCostoUnitario
                           JOIN inventarios i ON p.idProducto = i.idProducto
                           WHERE cp.nombreCategoria = @Categoria";

                SqlDataAdapter ad = new SqlDataAdapter(comando, connection);
                ad.SelectCommand.Parameters.AddWithValue("@Categoria", categoria);
                DataTable table = new DataTable();
                ad.Fill(table);
                return table;

            }
            catch (Exception es)
            {

                MessageBox.Show("el error es" + es.Message);
                return null;
            }


        }

        public bool calcularTotal()
        {
            try
            {
                SqlConnection sqlConnection = conexion.conectaDatabase();
                //comando para sumar (nunca la olvidare senito mirna)
                string comando = @"select sum(cantidadInventario * costoUnitario) as total from inventarios 
                                   inner join costoUnitarios on costoUnitarios.idCostoUnitario = inventarios.idProducto";
               
                SqlCommand cmd = new SqlCommand(comando, sqlConnection);
                // esto sirve para obtener un valor escalar, en este caso la suma total (escalar es que devuelve un solo valor)
                object result = cmd.ExecuteScalar();
                //si el resultado no es null o DBNull, entonces lo convierto a float
                
                if (result != null && result != DBNull.Value)
                {
                    float total = Convert.ToSingle(result);
                    MessageBox.Show("El total es: " + total);
                    return true;
                }
                else
                {
                    MessageBox.Show("No se pudo calcular el total.");
                    return false;
                }
            }
            catch (Exception es)
            {
                MessageBox.Show("Error al calcular el total: " + es.Message);
                return false;
            }
        }
        public bool calcularGanancia()
        {
            try
            {
                SqlConnection sqlConnection = conexion.conectaDatabase();
                //comando para sumar (nunca la olvidare senito mirna)
                string comando = @"select sum(cantidadInventario * precioUnitario) as total from inventarios 
                                   inner join precioUnitarios on precioUnitarios.idPrecioUnitario = inventarios.idProducto";

                SqlCommand cmd = new SqlCommand(comando, sqlConnection);
                // esto sirve para obtener un valor escalar, en este caso la suma total (escalar es que devuelve un solo valor)
                object result = cmd.ExecuteScalar();
                //si el resultado no es null o DBNull, entonces lo convierto a float

                if (result != null && result != DBNull.Value)
                {
                    float total = Convert.ToSingle(result);
                    MessageBox.Show("El total es: " + total);
                    return true;
                }
                else
                {
                    MessageBox.Show("No se pudo calcular el total.");
                    return false;
                }
            }
            catch (Exception es)
            {
                MessageBox.Show("Error al calcular el total: " + es.Message);
                return false;
            }
        }

        public bool calcularCantidad()
        {
            try
            {
                SqlConnection sqlConnection = conexion.conectaDatabase();
                string comando = @"select sum(cantidadInventario) as total from inventarios";

                SqlCommand cmd = new SqlCommand(comando, sqlConnection);
                //esto sirve para obtener un valor escalar, en este caso la suma total de cantidades
                object result = cmd.ExecuteScalar();
                //si el resultado no es null o DBNull, entonces lo convierto a float

                if (result != null && result != DBNull.Value)
                {
                    int total = Convert.ToInt32(result);
                    MessageBox.Show("La cantidad total es: " + total);
                    return true;
                }
                else
                {
                    MessageBox.Show("No se pudo calcular la cantidad total.");
                    return false;
                }
            }
            catch (Exception es)
            {
                MessageBox.Show("Error al calcular la cantidad total: " + es.Message);
                return false;
            }
        }




    }
}
