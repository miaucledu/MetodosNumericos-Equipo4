using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


//using NewRapshon;


namespace RaicesdePolinomios
{
    public partial class Polinomios : Form
    {
        private Form _formAnterior;

        public Polinomios(Form formAnterior)
        {
            InitializeComponent();
            _formAnterior = formAnterior;
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
           //this.Close();
           //MenuPrincipal Menu = new MenuPrincipal(this);  // 👈 le pasas el menú como referencia
           //Menu.Show();
        }
        public Polinomios()
        {
            InitializeComponent();
        }

        private void btnFalsi_Click(object sender, EventArgs e)
        {
           this.Hide();
           RegularFalsi RegulaFalsiForm = new RegularFalsi(this);
           RegulaFalsiForm.Show();
        }

        private void btnBiseccion_Click(object sender, EventArgs e)
        {
            this.Hide();
            Biseccion BiseccionForm = new Biseccion(this);
            BiseccionForm.Show();

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnNewton_Click(object sender, EventArgs e)
        {
            this.Hide();
            NewRapshon rapshonform = new NewRapshon(this);
            rapshonform.Show();
        }
    }
}
