using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace pryOlariagaInterfazGrafica
{
    public partial class frmCalculadora : Form
    {
        // Variables globales del form
        double calculo, numero1, numero2;
        public frmCalculadora()
        {
            InitializeComponent();
        }

        private void btnPresentar_Click(object sender, EventArgs e)
        {

        }

        private void lblApellido_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            numero1 = double.Parse(txtNum1.Text);
            numero2 = double.Parse(txtNum2.Text);

            //calculo division
            calculo = numero1 / numero2;
            txtResultado.Text = calculo.ToString();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            numero1 = double.Parse(txtNum1.Text);
            numero2 = double.Parse(txtNum2.Text);

            //calculo suma
            calculo = numero1 + numero2;
            txtResultado.Text = calculo.ToString();
        }

        private void btnRestar_Click(object sender, EventArgs e)
        {
            numero1 = double.Parse(txtNum1.Text);
            numero2 = double.Parse(txtNum2.Text);

            //calculo resta
            calculo = numero1 - numero2;
            txtResultado.Text = calculo.ToString();
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            numero1 = double.Parse(txtNum1.Text);
            numero2 = double.Parse(txtNum2.Text);

            //calculo multiplicacion
            calculo = numero1 * numero2;
            txtResultado.Text = calculo.ToString();
        }
    }
}
