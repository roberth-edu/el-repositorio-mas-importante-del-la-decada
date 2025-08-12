using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using modelos.conexion;
using modelos.entidades;

namespace vistas.formularios
{
    public partial class frmMenu: Form
    {
        public frmMenu()
        {
            this.FormClosing += (sender, e) => Application.Exit();
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            MostrarMenu();
        }

        private void btnPaginaPrincipal_Click(object sender, EventArgs e)
        {
            frmPaginaPrincipal paginaPrincipal = new frmPaginaPrincipal(); 
            paginaPrincipal.Show();
            this.Hide(); 
        }

        private void btnGastos_Click(object sender, EventArgs e)
        {
            frmGastos frmGastos = new frmGastos();
            frmGastos.Show();
            this.Hide();
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            frmInventarioOpciones frmInventario = new frmInventarioOpciones();
            frmInventario.Show();
            this.Hide();

        }
        private void MostrarMenu()
        {
            DataTable dataTable = menu.CargarMenu();
            dgvMenu.DataSource = dataTable;
            if (dgvMenu.Columns.Contains("idItemMenu"))
            {
                dgvMenu.Columns["idItemMenu"].Visible = false;
            }

            if (dgvProductos.Columns.Contains("idItemMenu"))
            {
                dgvProductos.Columns["idItemMenu"].Visible = false;
            }

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty (txtNombre.Text))
            {
                MessageBox.Show("ingresar un nombre");
            }
            menu nuevoMenu = new menu();
            nuevoMenu.Nombre = txtNombre.Text;
            nuevoMenu.Precio = float.Parse(txtPrecio.Text);
            if (dtpFecha.Value < DateTime.Today)
            {
                nuevoMenu.FechaCreacion = dtpFecha.MinDate = DateTime.Today;
                MessageBox.Show("No se pueden seleccionar fechas pasadas");
            }
            else
            {
                nuevoMenu.FechaCreacion = dtpFecha.MinDate = DateTime.Today;
            }
                nuevoMenu.InsertarMenu();
            MostrarMenu();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvMenu.SelectedRows.Count > 0)
            {
                int idItemMenu = Convert.ToInt32(dgvMenu.SelectedRows[0].Cells["idItemMenu"].Value);
                var menu = new menu() { IdItemMenu = idItemMenu};
                if (menu.eliminarMenu())
                {
                    dgvMenu.DataSource = menu.CargarMenu() ;
                }
            }
        }

        private void dgvMenu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            frmEmpleados frmEmpleados = new frmEmpleados();
            frmEmpleados.Show();
            this.Hide();
        }

        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void btnNumero2_Click(object sender, EventArgs e)
        {

        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            pnlCerrar.Visible = ! pnlCerrar.Visible;
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            frmIngresar frmIngresar = new frmIngresar();
            frmIngresar.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmIngresar frmIngresar = new frmIngresar();
            frmIngresar.Show();
            this.Hide();
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMenu.SelectedRows.Count == 0)
                {
                    MessageBox.Show("por favor seleccionar un producto");
                    return;
                }

                DataGridViewRow fila = dgvMenu.SelectedRows[0];

                if (fila.IsNewRow) return;

                object[] valores = new object[fila.Cells.Count];
                
                for (int i = 0; i < fila.Cells.Count; i++)
                {
                    valores[i] = fila.Cells[i].Value;
                }

                dgvProductos.Rows.Add(valores);
            }
            catch (Exception es)
            {

                MessageBox.Show("Error al agregar producto: " + es.Message);
            }


        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
