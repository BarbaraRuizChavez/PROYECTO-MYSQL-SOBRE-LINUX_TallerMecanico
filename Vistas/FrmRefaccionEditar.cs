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
using TallerMecanico.Datos;

namespace TallerMecanico.Vistas
{
    // Formulario para agregar o modificar una refacción.
    // Permite ingresar los datos de una refacción y guardarlos (crear o editar).
    public partial class FrmRefaccionEditar : Form
    {
        RefaccionController controller = new RefaccionController();
        int idRefaccion = 0;

        // Constructor para nueva refacción (modo creación).
        // Inicializa el formulario y configura los controles numéricos.
        public FrmRefaccionEditar()
        {
            try
            {
                InitializeComponent();
                ConfigurarControles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inicializar el formulario: " + ex.Message);
                this.Close();
            }
        }

        // Constructor para editar una refacción existente.
        // Recibe el ID de la refacción y carga sus datos en los controles.
        public FrmRefaccionEditar(int id) : this()
        {
            idRefaccion = id;
            CargarDatosParaEdicion();
        }

        // Configura las propiedades de los controles numéricos (decimales, incrementos, rangos).
        private void ConfigurarControles()
        {
            numPrecio.DecimalPlaces = 2;
            numPrecio.Increment = 10;
            numPrecio.Minimum = 0;
            numPrecio.Maximum = 1000000;

            numStockActual.DecimalPlaces = 0;
            numStockActual.Increment = 1;
            numStockActual.Minimum = 0;
            numStockActual.Maximum = 100000;

            numStockMinimo.DecimalPlaces = 0;
            numStockMinimo.Increment = 1;
            numStockMinimo.Minimum = 0;
            numStockMinimo.Maximum = 100000;
        }

        // Carga los datos de la refacción (obtenida por ID) en los controles del formulario.
        // Si la refacción no existe, muestra un mensaje y cierra el formulario.
        private void CargarDatosParaEdicion()
        {
            try
            {
                Refaccion r = controller.ObtenerPorId(idRefaccion);
                if (r != null)
                {
                    txtNombre.Text = r.Nombre;
                    txtMarca.Text = r.Marca;
                    txtProveedor.Text = r.Proveedor;
                    numPrecio.Value = r.PrecioUnitario;
                    numStockActual.Value = r.StockActual;
                    numStockMinimo.Value = r.StockMinimo;
                }
                else
                {
                    MessageBox.Show("No se pudo cargar la refacción. Puede que haya sido eliminada.");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
                this.Close();
            }
        }

        // Evento que se ejecuta al hacer clic en el botón Aceptar.
        // Valida los datos ingresados, construye el objeto Refaccion y llama al controlador
        // para crear o editar según corresponda. Si la operación es exitosa, cierra el formulario con DialogResult.OK.
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Ingrese el nombre de la refacción");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtMarca.Text))
                {
                    MessageBox.Show("Ingrese la marca de la refacción");
                    return;
                }

                decimal precio = numPrecio.Value;
                int stockActual = (int)numStockActual.Value;
                int stockMinimo = (int)numStockMinimo.Value;

                if (stockMinimo > stockActual)
                {
                    MessageBox.Show("El stock mínimo no puede ser mayor que el stock actual");
                    return;
                }

                Refaccion r = new Refaccion
                {
                    CodigoRefaccion = idRefaccion,
                    Nombre = txtNombre.Text.Trim(),
                    Marca = txtMarca.Text.Trim(),
                    PrecioUnitario = precio,
                    StockActual = stockActual,
                    StockMinimo = stockMinimo,
                    Proveedor = txtProveedor.Text.Trim()
                };

                string resultado;
                if (idRefaccion == 0)
                    resultado = controller.Crear(r);
                else
                    resultado = controller.Editar(r);

                if (resultado == "OK")
                {
                    MessageBox.Show("Operación realizada correctamente");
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
        // Cierra el formulario sin guardar cambios.
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
