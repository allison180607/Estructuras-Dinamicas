using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estructuras_Dinamicas.Formularios
{
    public partial class FrmPilas : Form
    { 
        Stack<int> pila=new Stack<int>(); //Creacion de la pila
        public FrmPilas()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            int elemento = int.Parse(tbnumero.Text);
            pila.Push(elemento); //Agrega un elemento a la pila

            lblpila.Text = MostrarElementos();
            tbnumero.Clear();
            tbnumero.Focus();
        }

        private string MostrarElementos()
        {
            string msn = "";

            foreach (int i in pila)
            {
                msn += " " + i.ToString() + " |";
            }

            return msn;
        
        }

        private void btnquitar_Click(object sender, EventArgs e)
        {
            try
            {
                pila.Pop();
                lblpila.Text = MostrarElementos();
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show("Estimado usuario, no se puede eliminar elementos, porque la pila esta vacia. Advertencia", MessageBoxButtons.OK);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
