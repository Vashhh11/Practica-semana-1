using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ejercicios
{
    public partial class Form1 : Form
    {
        int intentos = 0;
        int contador = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }



        private void btningresar_Click(object sender, EventArgs e)
        {
            {
                string Usuario = txtUsuario.Text;
                string Contraseña = txtContraseña.Text;

                if (Usuario == "admin" && Contraseña == "1234")
                {
                    MessageBox.Show("Bienvenido " + Usuario);
                    intentos = 0;
                }
                else
                {
                    intentos++;
                    if (intentos >= 3)
                    {
                        MessageBox.Show("Has alcanzado el máximo de intentos. El programa se cerrará.");
                        Application.Exit(); 
                    }
                    else
                    {
                        MessageBox.Show("Usuario o contraseña incorrectos. Intento " + intentos + " de 3.");
                    }
                }
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double temp;

            if (double.TryParse(txtTemperatura.Text, out temp))
            {
                double resultado;

                if (fahrenheit.Checked)
                {
                    resultado = (temp * 9 / 5) + 32;
                    txtResultado.Text = resultado.ToString("0.00") + " °F";
                }

                else if (celsius.Checked)
                {
                    resultado = (temp - 32) * 5 / 9;
                    txtResultado.Text = resultado.ToString("0.00") + " °C";
                }
                else
                {
                    MessageBox.Show("Seleccione una opción de conversión.");
                }
            }
            else
            {
                MessageBox.Show("Ingrese un valor numérico válido.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            contador++;
            Cont.Text = "Clics: " + contador;
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            double peso, altura;

            if (double.TryParse(txtPeso.Text, out peso) && double.TryParse(txtAltura.Text, out altura) && altura > 0)
            {
                double imc = peso / (altura * altura);
                string categoria = "";

                if (imc < 18.5) categoria = "Bajo peso";
                else if (imc < 24.9) categoria = "Normal";
                else if (imc < 29.9) categoria = "Sobrepeso";
                else categoria = "Obesidad";

                resultado.Text = "IMC: " + imc.ToString("0.00") + " - " + categoria;
            }
            else
            {
                MessageBox.Show("Ingrese valores numéricos válidos");
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
    
}
