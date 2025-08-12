using modelos.conexion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vistas.formularios
{
    public partial class frmMostrarInventarioComplemento: Form
    {
        public frmMostrarInventarioComplemento()
        {
            InitializeComponent();
            Cargarcomplementos();
            this.FormClosing += (cerrar, a) => Application.Exit();
        }

        private void frmMostrarInventarioComplemento_Load(object sender, EventArgs e)
        {
            

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Cargarcomplementos()
            //sirve para decir que aqui se almacenan los complementos

        {
            dgvComplemento.DataSource = Inventario.clasificar("Complementos");
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            frmInventarioAgregar frmInventario = new frmInventarioAgregar();
            frmInventario.Show();
            this.Hide();
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            if (dgvComplemento.SelectedRows.Count > 0)
            {
                int idProducto = Convert.ToInt32(dgvComplemento.SelectedRows[0].Cells["idProducto"].Value);

                var inventario = new Inventario() { IdInventario = idProducto };

                if (inventario.EliminarProducto())
                {
                    
                    dgvComplemento.DataSource = Inventario.clasificar("Complementos");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto para eliminar");
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            frmInventarioOpciones frmInventarioOpciones = new frmInventarioOpciones();
            frmInventarioOpciones.Show();
            this.Hide();
        }
        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {
            
        }
        //esta parte es para calcular la suma de precios y de cantidades
        private void btnCacular_Click(object sender, EventArgs e)
        {
            sumar();
            sumarObjetos();
            gananciaProducto();
        }
        private void sumar()
        {
            double total = 0;

            foreach (DataGridViewRow row in dgvComplemento.Rows)
            {
                total += Convert.ToDouble(row.Cells["costoUnitario"].Value ?? 0) *
                         Convert.ToInt32(row.Cells["cantidadInventario"].Value ?? 0);

            }

            txtPrecio.Text = total.ToString("C2");
        }
        private void gananciaProducto()
        {
            double precioUnitario = 0;
            foreach (DataGridViewRow data in dgvComplemento.Rows)
            {
                precioUnitario += (Convert.ToDouble(data.Cells["precioUnitario"].Value ?? 0) *
                                  Convert.ToInt16(data.Cells["cantidadInventario"].Value ?? 0)) -
                                  Convert.ToDouble(data.Cells["costoUnitario"].Value ?? 0) *
                                  Convert.ToInt32(data.Cells["cantidadInventario"].Value ?? 0);


            }
            txtGanancia.Text = precioUnitario.ToString("c2");
        }
        private void sumarObjetos()
        {
            double total = 0;
            foreach (DataGridViewRow row in dgvComplemento.Rows)
            {
                total += Convert.ToInt32(row.Cells["cantidadInventario"].Value ?? 0);
            }
            txtProducto.Text = total.ToString("N0");
        }

        private void btnPaginaPrincipal_Click(object sender, EventArgs e)
        {
            frmPaginaPrincipal paginaPrincipal = new frmPaginaPrincipal();
            paginaPrincipal.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmGastos frmGastos = new frmGastos();
            frmGastos.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmInventarioOpciones opciones = new frmInventarioOpciones();
            opciones.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmMenu frmMenu = new frmMenu();
            frmMenu.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            frmEmpleados frmEmpleados = new frmEmpleados();
            frmEmpleados.Show();
            this.Hide();
        }
    }
}
