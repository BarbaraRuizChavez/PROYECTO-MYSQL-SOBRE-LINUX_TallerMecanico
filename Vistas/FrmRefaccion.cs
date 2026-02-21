using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TallerMecanico.Controladores.SistemaTaller.Controllers;
using TallerMecanico.Vistas;


namespace TallerMecanico
{
    // Formulario principal para la gestión de refacciones.
    // Permite listar, agregar, modificar, eliminar y visualizar refacciones.
    public partial class FrmRefaccion : Form
    {
        RefaccionController controller = new RefaccionController();

        // Constructor del formulario.
        // Inicializa los componentes y carga los datos iniciales.
        public FrmRefaccion()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void FrmRefaccion_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        /// Carga la lista de refacciones en el DataGridView.
        private void CargarDatos()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = controller.Listar();

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
        }

        // Obtiene el ID de la refacción seleccionada en el DataGridView.
        // Retorna: El ID de la refacción seleccionada, o 0 si no hay ninguna fila seleccionada.
        private int ObtenerIdSeleccionado()
        {
            if (dataGridView1.CurrentRow != null)
            {
                return Convert.ToInt32(dataGridView1.CurrentRow.Cells["CodigoRefaccion"].Value);
            }
            return 0;
        }

        // Evento que se ejecuta al hacer clic en el botón Agregar.
        // Abre el formulario de edición en modo creación.
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                // Abrir formulario de edición con el ID seleccionado
                FrmRefaccionEditar frm = new FrmRefaccionEditar();
                // Si el formulario se cierra con OK, recargar los datos.
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario: " + ex.Message);
            }
        }

        // Evento que se ejecuta al hacer clic en el botón Modificar.
        // Abre el formulario de edición en modo modificación con el ID seleccionado.
        private void btnModificar_Click(object sender, EventArgs e)
        {
            int id = ObtenerIdSeleccionado();
            if (id == 0)
            {
                MessageBox.Show("Seleccione un registro.");
                return;
            }

            try
            {
                FrmRefaccionEditar frm = new FrmRefaccionEditar(id);
                if (frm.ShowDialog() == DialogResult.OK)
                    CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario: " + ex.Message);
            }
        }

        // Evento que se ejecuta al hacer clic en el botón Eliminar.
        // Solicita confirmación y elimina la refacción seleccionada.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int id = ObtenerIdSeleccionado();
            if (id == 0)
            {
                MessageBox.Show("Seleccione un registro.");
                return;
            }

            var confirmacion = MessageBox.Show(
                "¿Está seguro de eliminar el registro?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                string resultado = controller.Eliminar(id);
                if (resultado == "OK")
                {
                    MessageBox.Show("Registro eliminado.");
                    CargarDatos();
                }
                else
                {
                    MessageBox.Show(resultado); 
                }
            }
        }

        // Evento que se ejecuta al hacer clic en el botón Ver.
        // Recarga los datos en el DataGridView.
        private void btnVer_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        // Evento que se ejecuta al hacer clic en el botón Menú.
        // Regresa al formulario de menú principal y cierra el actual.
        private void btnMenu_Click(object sender, EventArgs e)
        {
            FrmMenu frm = new FrmMenu();
            frm.Show();
            this.Close();
        }
    }
}
