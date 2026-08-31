using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace pryOlariagaInterfazGrafica
{
    public partial class frmBotonComando : Form
    {
        public frmBotonComando()
        {
            InitializeComponent();
        }

        private void btnAlmacenar_Click(object sender, EventArgs e)
        {
            // Obtener datos y agregarlos a la lista
            string datos = $"Hola mi nombre es: {txtNombre.Text} {txtApellido.Text} - Tengo {txtEdad.Text} años - Estudio {txtCarrera.Text}";
            lstAlmacenar.Items.Add(datos);

            // Limpiar cajas de texto
            txtNombre.Clear();
            txtApellido.Clear();
            txtEdad.Clear();
            txtCarrera.Clear();

            // Regresar el foco al primer campo
            txtNombre.Focus();
        }


        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            if (txtNombre.Text != "")
            {
                txtApellido.Enabled = true;
            }
            else
            {
                txtApellido.Enabled = false;
            }


        }

        private void txtApellido_TextChanged(object sender, EventArgs e)
        {
            if (txtApellido.Text != "")
            {
                txtEdad.Enabled = true;
            }
            else
            {
                txtEdad.Enabled = false;
            }
        }

        private void txtEdad_TextChanged(object sender, EventArgs e)
        {
            if(txtEdad.Text !="")
            {
                txtCarrera.Enabled = true;
            }
            else
            {
                txtCarrera.Enabled = false;
            }
    }
}
}
