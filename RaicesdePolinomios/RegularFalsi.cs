using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using NCalc;


namespace RaicesdePolinomios
{
    public partial class RegularFalsi : Form
    {

        private Form formularioAnterior;
        public RegularFalsi(Form formularioAnterior)
        {
            InitializeComponent();
            InitializeComponent();
            tbValorA.Click += validarA;
            tbValorb.Click += validarB;
            tbError.Click += validarError;
            textBox1.Click += validarnumero;
            this.formularioAnterior = formularioAnterior;
        }

        private double Funcion(double x)
        {
            string Funcion = textBox1.Text;

            //remplaza esos simbolos por pow automaticamente
            Funcion = Funcion.Replace("^", "**");

            Expression e = new Expression(Funcion);

            //Parametro donde deifinimos el valor de x dentro de nuestra función
            e.Parameters["x"] = x;

            //evalua la expresion que le de el usuario en "e".
            object resultado = e.Evaluate();
            return Convert.ToDouble(resultado);


        }
        private void validarnumero(object sender, EventArgs e)
        {
            textBox1.Focus();
            TextBox textformatoadecuado = (TextBox)sender;
            if (!Double.TryParse(textformatoadecuado.Text, out double Formatoadecuado))
                MessageBox.Show("Querido usuario, el formato para escribir una potencia es así, ejemplo: (2x^2) se escribe así: (2 * x * x)");

        }
        private void validarA(object sender, EventArgs e)
        {
            TextBox textValorA = (TextBox)sender;

            if (!double.TryParse(textValorA.Text, out double valorA))
            {
                MessageBox.Show("Por favor, asegurate de escribir un número válido en A.");
                return;
            }
        }

        private void validarB(object sender, EventArgs e)
        {
            TextBox textValorB = (TextBox)sender;

            if (!double.TryParse(textValorB.Text, out double valorB))
            {
                MessageBox.Show("Por favor, asegurate escribir un número válidos en B.");
                return;
            }
        }

        private void validarError(object sender, EventArgs e)
        {
            TextBox textValorError = (TextBox)sender;

            if (!double.TryParse(textValorError.Text, out double ValorError))
            {
                MessageBox.Show("Por favor, ingresa un número válido en A.");
                return;
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //valor a, b y error. convertir los valores de entrada a double
            double a = double.Parse(tbValorA.Text);
            double b = double.Parse(tbValorb.Text);
            double errorDeseado = double.Parse(tbError.Text);

            //valores de xi, xi previo, error e iteracion
            double xi = 0;
            double xiprevio = 0;
            double error = 1;
            int iteracion = 0;

            do
            {
                //el valor de la funcion la evaluamos en a y b
                double fa = Funcion(a);
                double fb = Funcion(b);


                // Usamos la fórmula correcta
                xi = b - (fb * (b - a)) / (fb - fa);
                //y ahora la evaluamos en xi
                double fxi = Funcion(xi);

                //calcular error
                if (iteracion > 0)
                {
                    error = Math.Abs((xi - xiprevio) / xi);
                }

                //se agregan las filas a la datagrind
                dataGridView1.Rows.Add(iteracion + 1, a, b, fa, fb, xi, fxi, error.ToString("0.00000"));

                //compara el signo de f(xi) con f(a) y f(b)
                //si f(a) y f(B) tienen signos opuestos entonces si existe una raíz
                if (fa * fxi < 0)
                {
                    b = xi;

                }
                else
                    a = xi;

                xiprevio = xi;
                iteracion++;

            }
            //el programa se seguira ejecutando hasta que el error actual ya no sea mayor que el deseado
            while (error > errorDeseado);

            MessageBox.Show($"La raíz aproximada es: {xi}");
            label6.Text = xi.ToString();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {

            //limpiar los campos
            tbValorA.Clear();
            tbValorb.Clear();
            tbError.Clear();
            textBox1.Clear();

            dataGridView1.Rows.Clear();

            label6.Text = "-";
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Hide();
            Polinomios frm = new Polinomios(this);
            frm.Show();
        }
    }
}

