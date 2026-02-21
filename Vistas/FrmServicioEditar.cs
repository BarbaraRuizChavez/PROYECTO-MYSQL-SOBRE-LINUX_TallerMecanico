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

namespace TallerMecanico
{
    // Formulario para agregar o modificar un servicio.
    // Permite ingresar los datos de un servicio y guardarlos (crear o editar).
    public partial class FrmServicioEditar : Form
    {
        ServicioController controller = new ServicioController();
        int idServicio = 0;

        // Constructor para nuevo servicio
        public FrmServicioEditar()
        {
            InitializeComponent();
            ConfigurarControles();
        }

        // Constructor para editar servicio 
        public FrmServicioEditar(int id, string nombre, string descripcion, decimal costo, decimal tiempo) : this()
        {
            idServicio = id;
            txtNombre.Text = nombre;
            txtDescripcion.Text = descripcion;   
            numCosto.Value = costo;
            numTiempo.Value = tiempo; // tiempo en horas
        }

        // Configura propiedades de los controles numéricos y del cuadro de descripción.
        private void ConfigurarControles()
        {
            // Configurar NumericUpDown para costo
            numCosto.DecimalPlaces = 2;
            numCosto.Increment = 10;
            numCosto.Minimum = 0;
            numCosto.Maximum = 1000000;

            // Configurar NumericUpDown para tiempo (horas)
            numTiempo.DecimalPlaces = 1;
            numTiempo.Increment = 0.5m;
            numTiempo.Minimum = 0;
            numTiempo.Maximum = 100;

            txtDescripcion.Multiline = true;
            txtDescripcion.Height = 60;
        }

        // Evento que se ejecuta al hacer clic en el botón Aceptar.
        // Valida los datos ingresados, construye el objeto Servicio y llama al controlador
        // para crear o editar según corresponda. Si la operación es exitosa, cierra el formulario con DialogResult.OK.
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Ingrese el nombre del servicio");
                    return;
                }

                decimal costo = numCosto.Value;
                decimal tiempo = numTiempo.Value;

                if (tiempo <= 0)
                {
                    MessageBox.Show("El tiempo debe ser mayor a 0");
                    return;
                }

                Servicio servicio = new Servicio()
                {
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),   // <-- Asignar descripción
                    CostoBase = costo,
                    TiempoEstimado = tiempo
                };

                string resultado;
                if (idServicio == 0)
                {
                    resultado = controller.Crear(servicio);
                }
                else
                {
                    servicio.ClaveServicio = idServicio;
                    resultado = controller.Editar(servicio);
                }

                if (resultado == "OK")
                {
                    MessageBox.Show(idServicio == 0 ? "Servicio agregado correctamente" : "Servicio modificado correctamente");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error: " + resultado);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message);
            }
        }

        // Evento que se ejecuta al hacer clic en el botón Cancelar.
        // Cierra el formulario sin guardar cambios
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


