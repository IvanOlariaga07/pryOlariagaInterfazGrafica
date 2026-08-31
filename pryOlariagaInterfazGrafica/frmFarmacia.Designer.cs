namespace pryOlariagaInterfazGrafica
{
    partial class frmFarmacia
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
            lblCantidad = new Label();
            lblNombre = new Label();
            lblPrecio = new Label();
            lblPrecioIva = new Label();
            lblQuien = new Label();
            lblLaboratorio = new Label();
            txtCanti = new TextBox();
            txtNombre = new TextBox();
            txtPrecio = new TextBox();
            txtPrecioIva = new TextBox();
            txtQuien = new TextBox();
            txtLab = new TextBox();
            btnAlmacenar = new Button();
            lblTitulo = new Label();
            SuspendLayout();
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(107, 37);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 0;
            lblCantidad.Text = "Cantidad";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(107, 91);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(107, 200);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 2;
            lblPrecio.Text = "Precio";
            // 
            // lblPrecioIva
            // 
            lblPrecioIva.AutoSize = true;
            lblPrecioIva.Location = new Point(64, 240);
            lblPrecioIva.Name = "lblPrecioIva";
            lblPrecioIva.Size = new Size(83, 15);
            lblPrecioIva.TabIndex = 3;
            lblPrecioIva.Text = "Precio con IVA";
            // 
            // lblQuien
            // 
            lblQuien.AutoSize = true;
            lblQuien.Location = new Point(221, 37);
            lblQuien.Name = "lblQuien";
            lblQuien.Size = new Size(91, 15);
            lblQuien.TabIndex = 5;
            lblQuien.Text = "¿Quien registra?";
            // 
            // lblLaboratorio
            // 
            lblLaboratorio.AutoSize = true;
            lblLaboratorio.Location = new Point(236, 91);
            lblLaboratorio.Name = "lblLaboratorio";
            lblLaboratorio.Size = new Size(68, 15);
            lblLaboratorio.TabIndex = 6;
            lblLaboratorio.Text = "Laboratorio";
            // 
            // txtCanti
            // 
            txtCanti.Location = new Point(84, 55);
            txtCanti.Name = "txtCanti";
            txtCanti.Size = new Size(100, 23);
            txtCanti.TabIndex = 7;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(84, 119);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 8;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(162, 197);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(100, 23);
            txtPrecio.TabIndex = 9;
            // 
            // txtPrecioIva
            // 
            txtPrecioIva.Location = new Point(162, 240);
            txtPrecioIva.Name = "txtPrecioIva";
            txtPrecioIva.Size = new Size(100, 23);
            txtPrecioIva.TabIndex = 10;
            // 
            // txtQuien
            // 
            txtQuien.Location = new Point(220, 55);
            txtQuien.Name = "txtQuien";
            txtQuien.Size = new Size(100, 23);
            txtQuien.TabIndex = 12;
            // 
            // txtLab
            // 
            txtLab.Location = new Point(220, 118);
            txtLab.Name = "txtLab";
            txtLab.Size = new Size(100, 23);
            txtLab.TabIndex = 13;
            // 
            // btnAlmacenar
            // 
            btnAlmacenar.Location = new Point(153, 297);
            btnAlmacenar.Name = "btnAlmacenar";
            btnAlmacenar.Size = new Size(109, 35);
            btnAlmacenar.TabIndex = 14;
            btnAlmacenar.Text = "ALMACENAR";
            btnAlmacenar.UseVisualStyleBackColor = true;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(133, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(138, 15);
            lblTitulo.TabIndex = 15;
            lblTitulo.Text = "PRODUCTO - FARMACIA";
            lblTitulo.Click += lblTitulo_Click;
            // 
            // frmFarmacia
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(401, 375);
            Controls.Add(lblTitulo);
            Controls.Add(btnAlmacenar);
            Controls.Add(txtLab);
            Controls.Add(txtQuien);
            Controls.Add(txtPrecioIva);
            Controls.Add(txtPrecio);
            Controls.Add(txtNombre);
            Controls.Add(txtCanti);
            Controls.Add(lblLaboratorio);
            Controls.Add(lblQuien);
            Controls.Add(lblPrecioIva);
            Controls.Add(lblPrecio);
            Controls.Add(lblNombre);
            Controls.Add(lblCantidad);
            Name = "frmFarmacia";
            Text = "Farmacity";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCantidad;
        private Label lblNombre;
        private Label lblPrecio;
        private Label lblPrecioIva;
        private Label lblQuien;
        private Label lblLaboratorio;
        private TextBox txtCanti;
        private TextBox txtNombre;
        private TextBox txtPrecio;
        private TextBox txtPrecioIva;
        private TextBox txtQuien;
        private TextBox txtLab;
        private Button btnAlmacenar;
        private Label lblTitulo;
    }
}