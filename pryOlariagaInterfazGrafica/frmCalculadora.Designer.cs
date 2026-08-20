namespace pryOlariagaInterfazGrafica
{
    partial class frmCalculadora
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
            txtApellido = new TextBox();
            txtNombre = new TextBox();
            lblNum2 = new Label();
            lblNum1 = new Label();
            label1 = new Label();
            btnSumar = new Button();
            btnRestar = new Button();
            btnMultiplicar = new Button();
            btnDividir = new Button();
            lblResultado = new Label();
            txtResultado = new TextBox();
            SuspendLayout();
            // 
            // txtApellido
            // 
            txtApellido.BackColor = SystemColors.InactiveCaption;
            txtApellido.Location = new Point(128, 106);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(100, 23);
            txtApellido.TabIndex = 26;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GradientInactiveCaption;
            txtNombre.ForeColor = SystemColors.InfoText;
            txtNombre.Location = new Point(128, 64);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 25;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // lblNum2
            // 
            lblNum2.AutoSize = true;
            lblNum2.Font = new Font("Haettenschweiler", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNum2.Location = new Point(56, 112);
            lblNum2.Name = "lblNum2";
            lblNum2.Size = new Size(53, 17);
            lblNum2.TabIndex = 22;
            lblNum2.Text = "Numero 2:";
            lblNum2.Click += lblApellido_Click;
            // 
            // lblNum1
            // 
            lblNum1.AutoSize = true;
            lblNum1.Font = new Font("Haettenschweiler", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNum1.Location = new Point(56, 67);
            lblNum1.Name = "lblNum1";
            lblNum1.Size = new Size(53, 17);
            lblNum1.TabIndex = 21;
            lblNum1.Text = "Numero 1: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("MS Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(76, 24);
            label1.Name = "label1";
            label1.Size = new Size(120, 21);
            label1.TabIndex = 30;
            label1.Text = "CALCULATOR";
            // 
            // btnSumar
            // 
            btnSumar.Location = new Point(76, 169);
            btnSumar.Name = "btnSumar";
            btnSumar.Size = new Size(27, 23);
            btnSumar.TabIndex = 31;
            btnSumar.Text = "+";
            btnSumar.UseVisualStyleBackColor = true;
            // 
            // btnRestar
            // 
            btnRestar.Location = new Point(112, 169);
            btnRestar.Name = "btnRestar";
            btnRestar.Size = new Size(23, 23);
            btnRestar.TabIndex = 32;
            btnRestar.Text = "-";
            btnRestar.UseVisualStyleBackColor = true;
            // 
            // btnMultiplicar
            // 
            btnMultiplicar.Location = new Point(175, 169);
            btnMultiplicar.Name = "btnMultiplicar";
            btnMultiplicar.Size = new Size(30, 23);
            btnMultiplicar.TabIndex = 33;
            btnMultiplicar.Text = "x";
            btnMultiplicar.UseVisualStyleBackColor = true;
            // 
            // btnDividir
            // 
            btnDividir.Location = new Point(141, 169);
            btnDividir.Name = "btnDividir";
            btnDividir.Size = new Size(28, 23);
            btnDividir.TabIndex = 34;
            btnDividir.Text = "%";
            btnDividir.UseVisualStyleBackColor = true;
            btnDividir.Click += button4_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("MS Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(27, 212);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(95, 15);
            lblResultado.TabIndex = 35;
            lblResultado.Text = "Resultado: ";
            // 
            // txtResultado
            // 
            txtResultado.Location = new Point(112, 210);
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(100, 23);
            txtResultado.TabIndex = 36;
            // 
            // frmCalculadora
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(285, 260);
            Controls.Add(txtResultado);
            Controls.Add(lblResultado);
            Controls.Add(btnDividir);
            Controls.Add(btnMultiplicar);
            Controls.Add(btnRestar);
            Controls.Add(btnSumar);
            Controls.Add(label1);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(lblNum2);
            Controls.Add(lblNum1);
            Name = "frmCalculadora";
            Text = "Interfaz Grafica - Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtApellido;
        private TextBox txtNombre;
        private Label lblNum2;
        private Label lblNum1;
        private Label label1;
        private Button btnSumar;
        private Button btnRestar;
        private Button btnMultiplicar;
        private Button btnDividir;
        private Label lblResultado;
        private TextBox txtResultado;
    }
}