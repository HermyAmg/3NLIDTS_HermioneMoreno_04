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
using MySql.Data.MySqlClient;

namespace _3NLIDTS_HermioneMoreno_04
{
    public partial class Form1 : Form
    {
        string ConexionSQL = "Server=localhost;Port=3306;Database=registro;Uid=root;Pwd=1234;";

        public Form1()
        {
            InitializeComponent();
            tbNombre.TextChanged += validarNombre;
            tbApellido.TextChanged += validarApellido;
            tbEdad.TextChanged += validarEdad;
            tbEstatura.TextChanged += validarEstatura;
            tbTelefono.Leave += validarTelefono;
        }

        private void InsertarRegistro(string nombre, string apellido, string telefono, decimal estatura, int edad, string genero)
        {
            using (MySqlConnection conn = new MySqlConnection(ConexionSQL))
            {
                conn.Open();
                string insertquery = "INSERT INTO registro (nombre, apellidos, telefono, estatura, edad, genero) VALUES (@nombre, @apellidos, @telefono, @estatura, @edad, @genero)";
                using (MySqlCommand comando = new MySqlCommand(insertquery, conn))
                {
                    comando.Parameters.AddWithValue("@nombre", nombre);
                    comando.Parameters.AddWithValue("@apellidos", apellido);
                    comando.Parameters.AddWithValue("@telefono", telefono);
                    comando.Parameters.AddWithValue("@estatura", estatura);
                    comando.Parameters.AddWithValue("@edad", edad);
                    comando.Parameters.AddWithValue("@genero", genero);
                    comando.ExecuteNonQuery();
                }
                conn.Close();
            }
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
                genero = "M";
            }
            else if (rbMujer.Checked)
            {
                genero = "F";
            }
            else
            {
                genero = "no seleccionado";
            }
            InsertarRegistro(nombre, apellidos, telefono, Convert.ToDecimal(estatura), Convert.ToInt32(edad), genero);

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
