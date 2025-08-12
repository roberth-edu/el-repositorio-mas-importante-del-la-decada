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
    public partial class frmIngresar: Form
    {
        public frmIngresar()
        {
            InitializeComponent();
            this.FormClosing += (sender, e) => Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                Empleados p = new Empleados();
                p.NombreEmpleado = txtIngresarUsuario.Text;
                p.Contraseña1 = txtIngresarContraseña.Text;

                if (p.inicioDeSesion())
                {
                    if (p.Rol == "1") 
                    {
                        frmPaginaPrincipalEmpleado frmPagina = new frmPaginaPrincipalEmpleado();
                        frmPagina.Show();
                        this.Hide();
                    }

                    if (p.Rol == "2") 
                    {
                        frmPaginaPrincipal ingresar = new frmPaginaPrincipal();
                        ingresar.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ingresar: " + ex.Message);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmIngresar_Load(object sender, EventArgs e)
        {

        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtIngresarUsuario_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
