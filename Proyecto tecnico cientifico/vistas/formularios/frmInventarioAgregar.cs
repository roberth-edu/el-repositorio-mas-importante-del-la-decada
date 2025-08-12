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
    public partial class frmInventarioAgregar: Form
    {
        
        public frmInventarioAgregar()
        {
            InitializeComponent();
            this.FormClosing += (cerrar, a) => Application.Exit();
            CargarCategorias();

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

        private void frmInventario_Load(object sender, EventArgs e)
        {

            
        }
        private void CargarCategorias()
        {
            cbCategoria.Items.Add("Café");
            cbCategoria.Items.Add("Complementos");
            cbCategoria.SelectedIndex = 0;
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombreProducto.Text))
            {
                MessageBox.Show("ingresar nombre");
            }
            if (string.IsNullOrEmpty(cbCategoria.Text))
            {
                MessageBox.Show("ingresar categoria");
            }
            try
            {
                Inventario P = new Inventario();
                P.NombreProducto = txtNombreProducto.Text;
                P.Costo1 = float.Parse(txtCosto.Text);
                P.PrecioUnitario1 = float.Parse(txtPrecioUnitario.Text);
                P.Cantidad1 = int.Parse(txtCantidad.Text);
                P.Categoria = cbCategoria.Text;
                P.Fecha = dtpFecha.Value;
                P.InsertarProducto();
                
                MessageBox.Show("producto agregado correctamente");

            }
            catch (Exception es)
            {
                MessageBox.Show("el error es " + es.Message);
                
            }




        }

        private void button1_Click(object sender, EventArgs e)
        {
        }


        private void dvgInventario_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            { e.Handled = true; }
        }

        private void txtPrecioUnitario_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtCosto_KeyPress(object sender, KeyPressEventArgs e)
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

        private void iconButton1_Click(object sender, EventArgs e)
        {
            pnlCerrarSesion.Visible = !pnlCerrarSesion.Visible;
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            frmIngresar frmIngresar = new frmIngresar();
            frmIngresar.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string categoria = cbCategoria.Text;

            if (categoria == "Café")
            {
                var frmCafes = new frmmostrarInventarioCafe();
                frmCafes.Show();
                this.Hide();
            }
            else if (categoria == "Complementos")
            {
                var frmComplementos = new frmMostrarInventarioComplemento();
                frmComplementos.Show();
                this.Hide();
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmInventarioOpciones frmInventario = new frmInventarioOpciones();
            frmInventario.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}
