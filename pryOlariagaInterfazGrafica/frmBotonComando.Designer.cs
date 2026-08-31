namespace pryOlariagaInterfazGrafica
{
    partial class frmBotonComando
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
            txtCarrera = new TextBox();
            txtEdad = new TextBox();
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            lblCarrera = new Label();
            lblEdad = new Label();
            lblApellido = new Label();
            lblNombre = new Label();
            btnAlmacenar = new Button();
            helpProvider1 = new HelpProvider();
            lstAlmacenar = new ListBox();
            SuspendLayout();
            // 
            // txtCarrera
            // 
            txtCarrera.BackColor = SystemColors.GrayText;
            txtCarrera.Location = new Point(105, 203);
            txtCarrera.Name = "txtCarrera";
            txtCarrera.Size = new Size(100, 23);
            txtCarrera.TabIndex = 19;
            // 
            // txtEdad
            // 
            txtEdad.BackColor = SystemColors.GrayText;
            txtEdad.Location = new Point(105, 158);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(32, 23);
            txtEdad.TabIndex = 18;
            txtEdad.TextChanged += txtEdad_TextChanged;
            // 
            // txtApellido
            // 
            txtApellido.BackColor = SystemColors.GrayText;
            txtApellido.Location = new Point(105, 117);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(100, 23);
            txtApellido.TabIndex = 17;
            txtApellido.TextChanged += txtApellido_TextChanged;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GrayText;
            txtNombre.Location = new Point(105, 75);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 16;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // lblCarrera
            // 
            lblCarrera.AutoSize = true;
            lblCarrera.BackColor = SystemColors.ScrollBar;
            lblCarrera.Location = new Point(39, 211);
            lblCarrera.Name = "lblCarrera";
            lblCarrera.Size = new Size(48, 15);
            lblCarrera.TabIndex = 15;
            lblCarrera.Text = "Carrera:";
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.BackColor = SystemColors.ScrollBar;
            lblEdad.Location = new Point(51, 166);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(36, 15);
            lblEdad.TabIndex = 14;
            lblEdad.Text = "Edad:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.BackColor = SystemColors.ScrollBar;
            lblApellido.Location = new Point(33, 125);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(54, 15);
            lblApellido.TabIndex = 13;
            lblApellido.Text = "Apellido:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.BackColor = SystemColors.ScrollBar;
            lblNombre.Location = new Point(33, 78);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 12;
            lblNombre.Text = "Nombre:";
            // 
            // btnAlmacenar
            // 
            btnAlmacenar.BackColor = SystemColors.ActiveBorder;
            btnAlmacenar.Location = new Point(33, 282);
            btnAlmacenar.Name = "btnAlmacenar";
            btnAlmacenar.Size = new Size(86, 76);
            btnAlmacenar.TabIndex = 20;
            btnAlmacenar.Text = "ALMACENAR";
            btnAlmacenar.UseVisualStyleBackColor = false;
            btnAlmacenar.Click += btnAlmacenar_Click;
            // 
            // lstAlmacenar
            // 
            lstAlmacenar.BackColor = SystemColors.ScrollBar;
            lstAlmacenar.FormattingEnabled = true;
            lstAlmacenar.Location = new Point(144, 282);
            lstAlmacenar.Name = "lstAlmacenar";
            lstAlmacenar.Size = new Size(175, 79);
            lstAlmacenar.TabIndex = 21;
            lstAlmacenar.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // frmBotonComando
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.images__1_;
            ClientSize = new Size(365, 388);
            Controls.Add(lstAlmacenar);
            Controls.Add(btnAlmacenar);
            Controls.Add(txtCarrera);
            Controls.Add(txtEdad);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(lblCarrera);
            Controls.Add(lblEdad);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Name = "frmBotonComando";
            Text = "Interfaz Grafica - Boton Comando";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCarrera;
        private TextBox txtEdad;
        private TextBox txtApellido;
        private TextBox txtNombre;
        private Label lblCarrera;
        private Label lblEdad;
        private Label lblApellido;
        private Label lblNombre;
        private Button btnAlmacenar;
        private HelpProvider helpProvider1;
        private ListBox lstAlmacenar;
    }
}