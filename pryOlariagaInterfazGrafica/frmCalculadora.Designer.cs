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
            txtNum2 = new TextBox();
            txtNum1 = new TextBox();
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
            // txtNum2
            // 
            txtNum2.BackColor = SystemColors.InactiveCaption;
            txtNum2.Location = new Point(128, 106);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(100, 23);
            txtNum2.TabIndex = 26;
            // 
            // txtNum1
            // 
            txtNum1.BackColor = SystemColors.GradientInactiveCaption;
            txtNum1.ForeColor = SystemColors.InfoText;
            txtNum1.Location = new Point(128, 64);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(100, 23);
            txtNum1.TabIndex = 25;
            txtNum1.TextChanged += txtNombre_TextChanged;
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
            label1.Size = new Size(131, 21);
            label1.TabIndex = 30;
            label1.Text = "CALCULADORA";
            label1.Click += label1_Click;
            // 
            // btnSumar
            // 
            btnSumar.Location = new Point(76, 169);
            btnSumar.Name = "btnSumar";
            btnSumar.Size = new Size(33, 23);
            btnSumar.TabIndex = 31;
            btnSumar.Text = "+";
            btnSumar.UseVisualStyleBackColor = true;
            btnSumar.Click += btnSumar_Click;
            // 
            // btnRestar
            // 
            btnRestar.Location = new Point(112, 169);
            btnRestar.Name = "btnRestar";
            btnRestar.Size = new Size(30, 23);
            btnRestar.TabIndex = 32;
            btnRestar.Text = "-";
            btnRestar.UseVisualStyleBackColor = true;
            btnRestar.Click += btnRestar_Click;
            // 
            // btnMultiplicar
            // 
            btnMultiplicar.Location = new Point(148, 169);
            btnMultiplicar.Name = "btnMultiplicar";
            btnMultiplicar.Size = new Size(30, 23);
            btnMultiplicar.TabIndex = 33;
            btnMultiplicar.Text = "x";
            btnMultiplicar.UseVisualStyleBackColor = true;
            btnMultiplicar.Click += btnMultiplicar_Click;
            // 
            // btnDividir
            // 
            btnDividir.Location = new Point(184, 169);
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
            Controls.Add(txtNum2);
            Controls.Add(txtNum1);
            Controls.Add(lblNum2);
            Controls.Add(lblNum1);
            Name = "frmCalculadora";
            Text = "Interfaz Grafica - Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtNum2;
        private TextBox txtNum1;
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