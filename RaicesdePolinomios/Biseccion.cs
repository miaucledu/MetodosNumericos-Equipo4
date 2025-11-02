using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RaicesdePolinomios
{
    public partial class Biseccion : Form
    {
        private Form formularioAnterior;

        public Biseccion(Form formularioAnterior)
        {
            InitializeComponent();
            this.formularioAnterior = formularioAnterior;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Verifica si X o Y están vacios, si si, regresa y corta el codigo a ese punto
            if (string.IsNullOrEmpty(txtXA.Text) || string.IsNullOrEmpty(txtYB.Text))
            {
                MessageBox.Show("No se pueden dejar campos vacios en las coordenadas",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double a = double.Parse(txtA.Text);
            double b = double.Parse(txtB.Text);
            double c = double.Parse(txtC.Text);

            double x = double.Parse(txtXA.Text);
            double y = double.Parse(txtYB.Text);

            double error = double.Parse(txtValorI.Text);

            double fa, fb, xi, fxi, errorAct = 1;
            double xiAnte = 0;
            int iteracion = 0, maxItera = 30;

            string resultado = "Iteracion | a | b | f(a) | f(b) | xi | f(xi) | Error\n";
            resultado += "------------------------------------------------\n";

            DialogResult Resultado = MessageBox.Show("¿Ha revisado ya los datos ingresados?", "Verificacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Resultado == DialogResult.Yes)
            {

                while (errorAct > error)
                {
                    fa = (a * Math.Pow(x, 2)) + (b * x) + c;
                    fb = (a * Math.Pow(y, 2)) + (b * y) + c;

                    if (fa * fb > 0)
                    {
                        MessageBox.Show("Los valores f(x) y f(y) tienen el mismo signo.\n" +
        "El método de bisección NO puede encontrar una raiz en este intervalo.\n\n" +
        "Por favor, ingrese un intervalo donde f(x) y f(y) tengan signos opuestos.",
        "Error: Intervalo Inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    xi = (x + y) / 2;

                    fxi = (a * Math.Pow(xi, 2)) + (b * xi) + c;

                    if (iteracion > 0)
                    {
                        errorAct = Math.Abs((xi - xiAnte) / xi);
                    }

                    double ActX = x;
                    double ActY = y;

                    if (fa * fxi < 0)
                    {
                        y = xi;
                    }
                    else
                    {
                        x = xi;
                    }

                    xiAnte = xi;
                    iteracion++;

                    if (iteracion > maxItera)
                    {
                        MessageBox.Show("SE SUPERO EL NUMERO DE INTERACIONES", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    resultado += $"\n═══════════════════════════════════════════════\n";
                    resultado += $"RAÍZ APROXIMADA: {xi:F8}\n";
                    resultado += $"ERROR FINAL: {errorAct:F10}\n";
                    resultado += $"ITERACIONES: {iteracion}";

                    MessageBox.Show(resultado, "Resultados del Método de Bisección",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtXA.Text) || string.IsNullOrEmpty(txtYB.Text))
            {
                MessageBox.Show("No se pueden dejar campos vacios en las coordenadas",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double a = double.Parse(txtA.Text);
            double b = double.Parse(txtB.Text);
            double c = double.Parse(txtC.Text);
            double d = double.Parse(txtD.Text);

            double x = double.Parse(txtXA.Text);
            double y = double.Parse(txtYB.Text);

            double error = double.Parse(txtValorI.Text);
            double fa, fb, xi, fxi, errorAct = 10;
            double xiAnte = 0;
            int iteracion = 0, maxItera = 30;

            string resultado = "Iteración | x | y | xi | f(xi) | Error\n";
            resultado += "------------------------------------------------\n";


            DialogResult Resultado = MessageBox.Show("¿Ha revisado ya los datos ingresados?", "Verificacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Resultado == DialogResult.Yes)
            {

                while (errorAct > error)
                {
                    fa = (a * Math.Pow(x, 3)) + (b * Math.Pow(x, 2)) + (c * x) + d; //(a * Math.Pow(x, 2)) + (b * x) + c;
                    fb = (a * Math.Pow(y, 3)) + (b * Math.Pow(y, 2)) + (c * y) + d;

                    if (fa * fb > 0)
                    {
                        MessageBox.Show("Los valores f(x) y f(y) tienen el mismo signo.\n" +
        "El método de bisección NO puede encontrar una raiz en este intervalo.\n\n" +
        "Por favor, ingrese un intervalo donde f(x) y f(y) tengan signos opuestos.",
        "Error: Intervalo Inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    xi = (x + y) / 2;

                    fxi = (a * Math.Pow(xi, 3)) + (b * Math.Pow(xi, 2)) + (c * xi) + d;

                    if (iteracion > 0)
                    {
                        errorAct = Math.Abs((xi - xiAnte) / xi);
                    }

                    double ActX = x;
                    double ActY = y;

                    if (fa * fxi < 0)
                    {
                        y = xi;
                    }
                    else
                    {
                        x = xi;
                    }

                    xiAnte = xi;
                    iteracion++;

                    if (iteracion > maxItera)
                    {
                        MessageBox.Show("SE SUPERO EL NUMERO DE INTERACIONES", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    resultado += $"\n═══════════════════════════════════════════════\n";
                    resultado += $"RAÍZ APROXIMADA: {xi:F8}\n";
                    resultado += $"ERROR FINAL: {errorAct:F10}\n";
                    resultado += $"ITERACIONES: {iteracion}";

                    MessageBox.Show(resultado, "Resultados del Método de Bisección",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                return;
            }
        }

        private void btnAceptar11_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtXA.Text) || string.IsNullOrEmpty(txtYB.Text))
            {
                MessageBox.Show("No se pueden dejar campos vacios en las coordenadas",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double a = double.Parse(txtA.Text);
            double b = double.Parse(txtB.Text);
            double c = double.Parse(txtC.Text);
            double d = double.Parse(txtD.Text);
            double f = double.Parse(txtE.Text);

            double x = double.Parse(txtXA.Text);
            double y = double.Parse(txtYB.Text);

            double error = double.Parse(txtValorI.Text);
            double fa, fb, xi, fxi, errorAct = 1;
            double xiAnte = 0;
            int iteracion = 0, maxItera = 30;

            string resultado = "Iteracion | a | b | f(a) | f(b) | xi | f(xi) | Error\n";
            resultado += "------------------------------------------------\n";

            DialogResult Resultado = MessageBox.Show("¿Ha revisado ya los datos ingresados?", "Verificacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Resultado == DialogResult.Yes)
            {

                while (errorAct > error)
                {
                    fa = (a * Math.Pow(x, 4)) + (b * Math.Pow(x, 3)) + (c * Math.Pow(x, 2)) + (d * x) + f;
                    fb = (a * Math.Pow(y, 4)) + (b * Math.Pow(y, 3)) + (c * Math.Pow(y, 2)) + (d * y) + f;

                    if (fa * fb > 0)
                    {
                        MessageBox.Show("Los valores f(x) y f(y) tienen el mismo signo.\n" +
        "El método de bisección NO puede encontrar una raiz en este intervalo.\n\n" +
        "Por favor, ingrese un intervalo donde f(x) y f(y) tengan signos opuestos.",
        "Error: Intervalo Inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    xi = (x + y) / 2;

                    fxi = (a * Math.Pow(xi, 4)) + (b * Math.Pow(xi, 3)) + (c * Math.Pow(xi, 2)) + (d * xi) + f;

                    if (iteracion > 0)
                    {
                        errorAct = Math.Abs((xi - xiAnte) / xi);
                    }

                    double ActX = x;
                    double ActY = y;

                    if (fa * fxi < 0)
                    {
                        y = xi;
                    }
                    else
                    {
                        x = xi;
                    }

                    xiAnte = xi;
                    iteracion++;

                    if (iteracion > maxItera)
                    {
                        MessageBox.Show("SE SUPERO EL NUMERO DE INTERACIONES", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    resultado += $"\n═══════════════════════════════════════════════\n";
                    resultado += $"RAÍZ APROXIMADA: {xi:F8}\n";
                    resultado += $"ERROR FINAL: {errorAct:F10}\n";
                    resultado += $"ITERACIONES: {iteracion}";

                    MessageBox.Show(resultado, "Resultados del Método de Bisección",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                return;
            }
        }

        private void rbtnGrado4_CheckedChanged(object sender, EventArgs e)
        {
            panel2.Visible = false;
            panel3.Visible = false;
            panel1.Visible = true;
            txtA.Text = string.Empty;
            txtB.Text = string.Empty;
            txtC.Text = string.Empty;
            txtD.Text = string.Empty;
            txtE.Text = string.Empty;
            txtXA.Text = string.Empty;
            txtYB.Text = string.Empty;
            txtValorI.Text = string.Empty;
        }

        private void rbtnGrado3_CheckedChanged(object sender, EventArgs e)
        {
            panel2.Visible = false;
            panel3.Visible = true;
            panel1.Visible = false;
            textBox7.Text = string.Empty;
            textBox6.Text = string.Empty;
            textBox5.Text = string.Empty;
            textBox4.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox1.Text = string.Empty;
            
        }

        private void rbtnGrado2_CheckedChanged(object sender, EventArgs e)
        {
            panel2.Visible = true;
            panel3.Visible = false;
            panel1.Visible = false;
            textBox13.Text = string.Empty;
            textBox12.Text = string.Empty;
            textBox11.Text = string.Empty;
            textBox10.Text = string.Empty;
            textBox9.Text = string.Empty;
            textBox8.Text = string.Empty;
          

        }

        private void btnAceptar1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Polinomios frm = new Polinomios(this);  
            frm.Show();
        }
    }
}
