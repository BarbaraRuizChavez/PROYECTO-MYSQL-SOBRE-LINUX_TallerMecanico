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
using TallerMecanico.Modelos;
using TallerMecanico.Vistas;

namespace TallerMecanico
{
    // Formulario principal para la gestión de servicios.
    // Muestra una lista de servicios y permite agregar, modificar, eliminar y actualizar.
    public partial class FrmServicio : Form
    {
        ServicioController controller = new ServicioController();
        int idSeleccionado = 0;

        // Constructor del formulario.
        // Inicializa los componentes y carga los datos iniciales.
        public FrmServicio()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void FrmServicio_Load(object sender, EventArgs e)
        {
            ConfigurarDataGridView();
            CargarDatos();
        }

        // Configura las propiedades básicas del DataGridView.
        private void ConfigurarDataGridView()
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
        }

        // Carga la lista de servicios en el DataGridView.
        private void CargarDatos()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = controller.Listar();
        }

        // Obtiene el ID del servicio seleccionado en la fila actual y lo asigna a idSeleccionado.
        private void LeerIdSeleccionado()
        {
            if (dataGridView1.CurrentRow != null)
            {
                idSeleccionado = Convert.ToInt32(
                    dataGridView1.CurrentRow.Cells["ClaveServicio"].Value
                );
            }
            else
            {
                idSeleccionado = 0;
            }
        }

        // Evento que se ejecuta al hacer clic en una celda del DataGridView.
        // Actualiza el ID seleccionado.
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            LeerIdSeleccionado();
        }

        // Evento que se ejecuta al hacer clic en el botón Agregar.
        // Abre el formulario de edición en modo creación.
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            FrmServicioEditar frm = new FrmServicioEditar();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarDatos();
            }
        }

        // Evento que se ejecuta al hacer clic en el botón Modificar.
        // Abre el formulario de edición en modo modificación con los datos del servicio seleccionado.
        private void btnModificar_Click(object sender, EventArgs e)
        {
            LeerIdSeleccionado();
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un registro.");
                return;
            }

            // Obtener el servicio completo 
            Servicio s = controller.Listar().Find(x => x.ClaveServicio == idSeleccionado);
            if (s == null)
            {
                MessageBox.Show("No se pudo obtener el servicio seleccionado.");
                return;
            }

            FrmServicioEditar frm = new FrmServicioEditar(
                s.ClaveServicio,
                s.Nombre,
                s.Descripcion,   
                s.CostoBase,
                s.TiempoEstimado
            );

            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarDatos();
            }
        }

        // Evento que se ejecuta al hacer clic en el botón Eliminar.
        // Solicita confirmación y elimina el servicio seleccionado.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            LeerIdSeleccionado();
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un registro.");
                return;
            }

            var confirmacion = MessageBox.Show(
                "¿Está seguro de eliminar el registro?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmacion == DialogResult.Yes)
            {
                // Verificar resultado de Eliminar
                string resultado = controller.Eliminar(idSeleccionado);
                if (resultado == "OK")
                {
                    MessageBox.Show("Registro eliminado.");
                    CargarDatos();
                    idSeleccionado = 0;
                }
                else
                {
                    MessageBox.Show("Error al eliminar: " + resultado);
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
