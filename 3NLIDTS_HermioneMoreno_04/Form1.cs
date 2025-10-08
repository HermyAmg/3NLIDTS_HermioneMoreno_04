using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_HermioneMoreno_04
{
    public partial class Form1 : Form
        {
            public Form1()
            {
                InitializeComponent();
                tbNombre.TextChanged += validarNombre;
                tbApellido.TextChanged += validarApellido;
                tbEdad.TextChanged += validarEdad;
                tbEstatura.TextChanged += validarEstatura;
                tbTelefono.Leave += validarTelefono;
            }

            private bool esenterovalido(string valor)
            {
                return Regex.IsMatch(valor, @"^[a-zA-Z\s]+$");
            }

            private bool edadvalida(string valor)
            {
                return Regex.IsMatch(valor, @"^[0-9]+$");
            }

            private bool telefonovalida(string valor)
            {
                return Regex.IsMatch(valor, @"^[0-9]+$");
            }

            private void validarNombre(object sender, EventArgs e)
            {
                TextBox textBox = (TextBox)sender;
                if (!esenterovalido(textBox.Text))
                {
                    MessageBox.Show("por favor ingrese un nombre valido", "ERROR");
                    textBox.Clear();
                }
            }

            private void validarApellido(object sender, EventArgs e)
            {
                TextBox textBox = (TextBox)sender;
                if (!esenterovalido(textBox.Text))
                {
                    MessageBox.Show("por favor ingrese un nombre valido", "ERROR");
                    textBox.Clear();
                }
            }

            private void validarEdad(object sender, EventArgs e)
            {
                TextBox textBox = (TextBox)sender;
                if (!edadvalida(textBox.Text))
                {
                    MessageBox.Show("por favor ingrese una edad valida", "ERROR");
                    textBox.Clear();
                }
            }
            private void validarEstatura(object sender, EventArgs e)
            {

            }
            private void validarTelefono(object sender, EventArgs e)
            {
                TextBox textBox = (TextBox)sender;
                if (!telefonovalida(textBox.Text))
                {
                    MessageBox.Show("por favor ingrese una edad valida", "ERROR");
                    textBox.Clear();
                }
            }
           
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text;
            string apellidos = tbApellido.Text;
            string telefono = tbTelefono.Text;
            string estatura = tbEstatura.Text;
            string edad = tbEdad.Text;
            string genero = "";
            if (rbHombre.Checked)
            {
                genero = "masculino";
            }
            else if (rbMujer.Checked)
            {
                genero = "femenino";
            }
            else
            {
                genero = "no seleccionado";
            }
            string datos = $"nombre:{nombre}\n Apellidos:{apellidos}\r\n telefono:{telefono}\r\n estatura:{estatura}\r\n edad:{edad}\r\n" +
                $"genero: {genero}\r\n";
            MessageBox.Show(datos, "valores guardados", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //aa
            //ss
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            tbNombre.Clear();
            tbApellido.Clear();
            tbTelefono.Clear();
            tbEstatura.Clear();
            tbEdad.Clear();
            rbHombre.Checked = false;
            rbMujer.Checked = false;
        }
    }
}
