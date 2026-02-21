using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TallerMecanico.Vistas
{
    // Formulario principal de menú que permite navegar a las diferentes secciones del sistema.
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void btnServicios_Click(object sender, EventArgs e)
        {
            FrmServicio frm = new FrmServicio();
            frm.Show();
            this.Hide();
        }

        private void btnRefacciones_Click(object sender, EventArgs e)
        {
            FrmRefaccion frm = new FrmRefaccion();
            frm.Show();
            this.Hide();
        }

    }
}
