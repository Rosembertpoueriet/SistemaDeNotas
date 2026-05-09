using System.Security.Policy;

namespace SistemaDeNotas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cboTipo.SelectedIndex = 0;   // seleccionar primer ítem
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnEjecutar_Click(object sender, EventArgs e)
        {
            if (cboTipo.SelectedIndex == 0)   // Tabla de ingresar nota
            {
                // Lógica para ingresar nota
            }
        }

        private void cboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

