namespace vistas.formularios
{
    partial class frmInventarioOpciones
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnPaginaEmpleado = new System.Windows.Forms.Button();
            this.btnPaginaMenu = new System.Windows.Forms.Button();
            this.btnPaginaInventario = new System.Windows.Forms.Button();
            this.btnPaginaGastos = new System.Windows.Forms.Button();
            this.btnPaginaPrincipal = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblPaginaGasto = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.iconButton2 = new FontAwesome.Sharp.IconButton();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.btnSalir = new FontAwesome.Sharp.IconButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(161)))), ((int)(((byte)(90)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnPaginaEmpleado);
            this.panel1.Controls.Add(this.btnPaginaMenu);
            this.panel1.Controls.Add(this.btnPaginaInventario);
            this.panel1.Controls.Add(this.btnPaginaGastos);
            this.panel1.Controls.Add(this.btnPaginaPrincipal);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(0, 1);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(314, 1002);
            this.panel1.TabIndex = 1;
            // 
            // btnPaginaEmpleado
            // 
            this.btnPaginaEmpleado.Location = new System.Drawing.Point(4, 791);
            this.btnPaginaEmpleado.Margin = new System.Windows.Forms.Padding(4);
            this.btnPaginaEmpleado.Name = "btnPaginaEmpleado";
            this.btnPaginaEmpleado.Size = new System.Drawing.Size(304, 102);
            this.btnPaginaEmpleado.TabIndex = 5;
            this.btnPaginaEmpleado.Text = "Empleado";
            this.btnPaginaEmpleado.UseVisualStyleBackColor = true;
            this.btnPaginaEmpleado.Click += new System.EventHandler(this.btnPaginaEmpleado_Click);
            // 
            // btnPaginaMenu
            // 
            this.btnPaginaMenu.Location = new System.Drawing.Point(4, 635);
            this.btnPaginaMenu.Margin = new System.Windows.Forms.Padding(4);
            this.btnPaginaMenu.Name = "btnPaginaMenu";
            this.btnPaginaMenu.Size = new System.Drawing.Size(304, 97);
            this.btnPaginaMenu.TabIndex = 4;
            this.btnPaginaMenu.Text = "Menu";
            this.btnPaginaMenu.UseVisualStyleBackColor = true;
            this.btnPaginaMenu.Click += new System.EventHandler(this.btnPaginaMenu_Click);
            // 
            // btnPaginaInventario
            // 
            this.btnPaginaInventario.Location = new System.Drawing.Point(4, 493);
            this.btnPaginaInventario.Margin = new System.Windows.Forms.Padding(4);
            this.btnPaginaInventario.Name = "btnPaginaInventario";
            this.btnPaginaInventario.Size = new System.Drawing.Size(304, 98);
            this.btnPaginaInventario.TabIndex = 3;
            this.btnPaginaInventario.Text = "Inventario";
            this.btnPaginaInventario.UseVisualStyleBackColor = true;
            this.btnPaginaInventario.Click += new System.EventHandler(this.btnPaginaInventario_Click);
            // 
            // btnPaginaGastos
            // 
            this.btnPaginaGastos.Location = new System.Drawing.Point(4, 358);
            this.btnPaginaGastos.Margin = new System.Windows.Forms.Padding(4);
            this.btnPaginaGastos.Name = "btnPaginaGastos";
            this.btnPaginaGastos.Size = new System.Drawing.Size(304, 94);
            this.btnPaginaGastos.TabIndex = 2;
            this.btnPaginaGastos.Text = "gastos";
            this.btnPaginaGastos.UseVisualStyleBackColor = true;
            this.btnPaginaGastos.Click += new System.EventHandler(this.btnPaginaGastos_Click);
            // 
            // btnPaginaPrincipal
            // 
            this.btnPaginaPrincipal.Location = new System.Drawing.Point(4, 216);
            this.btnPaginaPrincipal.Margin = new System.Windows.Forms.Padding(4);
            this.btnPaginaPrincipal.Name = "btnPaginaPrincipal";
            this.btnPaginaPrincipal.Size = new System.Drawing.Size(304, 100);
            this.btnPaginaPrincipal.TabIndex = 1;
            this.btnPaginaPrincipal.Text = "Pagina principal";
            this.btnPaginaPrincipal.UseVisualStyleBackColor = true;
            this.btnPaginaPrincipal.Click += new System.EventHandler(this.btnPaginaPrincipal_Click_1);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.btnSalir);
            this.panel2.Controls.Add(this.lblPaginaGasto);
            this.panel2.Location = new System.Drawing.Point(312, 2);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1599, 152);
            this.panel2.TabIndex = 2;
            // 
            // lblPaginaGasto
            // 
            this.lblPaginaGasto.AutoSize = true;
            this.lblPaginaGasto.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaginaGasto.Location = new System.Drawing.Point(659, 57);
            this.lblPaginaGasto.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPaginaGasto.Name = "lblPaginaGasto";
            this.lblPaginaGasto.Size = new System.Drawing.Size(232, 38);
            this.lblPaginaGasto.TabIndex = 0;
            this.lblPaginaGasto.Text = "Pagina Gastos";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(497, 279);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(332, 39);
            this.label1.TabIndex = 5;
            this.label1.Text = "inventario para cafes";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1299, 279);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(472, 39);
            this.label2.TabIndex = 6;
            this.label2.Text = "inventario para complementos";
            // 
            // iconButton2
            // 
            this.iconButton2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(161)))), ((int)(((byte)(90)))));
            this.iconButton2.BackgroundImage = global::vistas.Properties.Resources._3093536_removebg_preview;
            this.iconButton2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.iconButton2.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton2.IconColor = System.Drawing.Color.Black;
            this.iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton2.Location = new System.Drawing.Point(1270, 342);
            this.iconButton2.Name = "iconButton2";
            this.iconButton2.Size = new System.Drawing.Size(518, 504);
            this.iconButton2.TabIndex = 4;
            this.iconButton2.UseVisualStyleBackColor = false;
            this.iconButton2.Click += new System.EventHandler(this.iconButton2_Click);
            // 
            // iconButton1
            // 
            this.iconButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(161)))), ((int)(((byte)(90)))));
            this.iconButton1.BackgroundImage = global::vistas.Properties.Resources._134_1348448_free_download_png_and_vector_iconos_de_cafe_png_removebg_preview;
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton1.IconColor = System.Drawing.Color.Black;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.Location = new System.Drawing.Point(411, 342);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(518, 504);
            this.iconButton1.TabIndex = 3;
            this.iconButton1.UseVisualStyleBackColor = false;
            this.iconButton1.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.IconChar = FontAwesome.Sharp.IconChar.Navicon;
            this.btnSalir.IconColor = System.Drawing.Color.Black;
            this.btnSalir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSalir.Location = new System.Drawing.Point(1409, 30);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(99, 94);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = global::vistas.Properties.Resources.image_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(310, 169);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // frmInventarioOpciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 999);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.iconButton2);
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "frmInventarioOpciones";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmInventarioOpciones";
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnPaginaEmpleado;
        private System.Windows.Forms.Button btnPaginaMenu;
        private System.Windows.Forms.Button btnPaginaInventario;
        private System.Windows.Forms.Button btnPaginaGastos;
        private System.Windows.Forms.Button btnPaginaPrincipal;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel2;
        private FontAwesome.Sharp.IconButton btnSalir;
        private System.Windows.Forms.Label lblPaginaGasto;
        private FontAwesome.Sharp.IconButton iconButton1;
        private FontAwesome.Sharp.IconButton iconButton2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}