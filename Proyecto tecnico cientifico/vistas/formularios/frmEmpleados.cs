using modelos.conexion;
using modelos.entidades;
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
    public partial class frmEmpleados: Form
    {
        public frmEmpleados()
        {
            this.FormClosing += (cerrar, a) => Application.Exit();
            InitializeComponent();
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

        private void btnMenu_Click(object sender, EventArgs e)
        {
            frmMenu frmMenu = new frmMenu();
            frmMenu.Show();
            this.Hide();
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            frmEmpleados frmEmpleados = new frmEmpleados();
            frmEmpleados.Show();
            this.Hide();
        }

        private void mostrarEmpleados()
        {
            dgvGraficoEmpleado.DataSource = Empleados.mostraEmpleado();
            if (dgvGraficoEmpleado.Columns.Contains("idUsuario"))
            {
                dgvGraficoEmpleado.Columns["idUsuario"].Visible = false;
            }
        }

        private void btnAgregarEmpleado_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreEmpleado.Text))
            {
                MessageBox.Show("Ingrese el nombre del empleado");
                return;
            }

            if (!int.TryParse(txtTelefono.Text, out int telefono))
            {
                MessageBox.Show("Teléfono debe ser un número válido");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                MessageBox.Show("Ingrese una contraseña");
                return;
            }

            try
            {
                Empleados nuevo = new Empleados()
                {
                    NombreEmpleado = txtNombreEmpleado.Text,
                    Telefono = telefono,
                    EmailEmpleado = txtEmailEmpleado.Text,
                    Contraseña1 = txtContraseña.Text,
                    Inicio = dtpFechaEmpleado.MinDate = DateTime.Today,
                    Rol = cbRol.Text
                    
                };

                if (dtpFechaEmpleado.MinDate< DateTime.Today)
                {

                }

                if (nuevo.insertarEmpleado())
                {
                    MessageBox.Show("Empleado registrado exitosamente");
                    mostrarEmpleados();

                }
                else
                {
                    MessageBox.Show("Error al registrar empleado");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }


        

        private void frmEmpleados_Load(object sender, EventArgs e)
        {
            mostrarEmpleados();
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            pnlCerrarSesion.Visible = !pnlCerrarSesion.Visible;
        }
        private void opción1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            Empleados empleados = new Empleados();
            if (dgvGraficoEmpleado.SelectedRows.Count > 0)
            {
                int idPersona = Convert.ToInt32(dgvGraficoEmpleado.SelectedRows[0].Cells["idUsuario"].Value);
                empleados.IdPersona = idPersona;
                if (empleados.eliminarEmpleado())
                {
                    MessageBox.Show("Empleado eliminado exitosamente");
                    mostrarEmpleados();
                }
                else
                {
                    MessageBox.Show("Error al eliminar empleado");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un empleado para eliminar");
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            frmIngresar frmIngresar = new frmIngresar();
            frmIngresar.Show();
            this.Hide();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
