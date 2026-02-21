using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TallerMecanico.Datos;
using MySql.Data.MySqlClient;

namespace TallerMecanico.Controladores.SistemaTaller.Controllers
{
    // Controlador que gestiona las operaciones de negocio relacionadas con las refacciones.
    // Proporciona métodos para listar, obtener, crear, editar y eliminar refacciones,
    // aplicando las validaciones correspondientes antes de interactuar con la capa de datos.
    public class RefaccionController
    {
        private RefaccionRepository repo = new RefaccionRepository();

        // Obtiene todas las refacciones activas disponibles en el sistema.
        // Retorna: Lista de objetos Refaccion que representan las refacciones activas.
        public List<Refaccion> Listar()
        {
            return repo.ObtenerTodos();
        }

        // Obtiene una refacción específica por su identificador único.
        // Parámetros:
        //   id: Identificador de la refacción (debe ser mayor que cero).
        // Retorna: El objeto Refaccion correspondiente al ID proporcionado,
        //          o null si el ID no es válido o no existe la refacción.
        public Refaccion ObtenerPorId(int id)
        {
            if (id <= 0)
                return null;
            return repo.ObtenerPorId(id);
        }

        // Crea una nueva refacción en el sistema, previa validación de los datos.
        // Parámetros:
        //   refaccion: Objeto Refaccion con los datos de la refacción a crear.
        // Retorna: Una cadena que indica el resultado de la operación:
        //          "OK" si la creación fue exitosa,
        //          o un mensaje de error descriptivo si falla la validación o la operación en la base de datos.
        public string Crear(Refaccion refaccion)
        {
            string validacion = Validar(refaccion);
            if (validacion != "OK")
                return validacion;

            try
            {
                repo.Agregar(refaccion);
                return "OK";
            }
            catch (Exception ex)
            {
                return "Error al guardar: " + ex.Message;
            }
        }

        // Modifica una refacción existente, aplicando las validaciones de negocio.
        // Parámetros:
        //   refaccion: Objeto Refaccion con los datos actualizados.
        //              Debe incluir un CodigoRefaccion válido.
        // Retorna: Una cadena que indica el resultado de la operación:
        //          "OK" si la modificación fue exitosa,
        //          o un mensaje de error descriptivo si falla la validación o la operación en la base de datos.
        public string Editar(Refaccion refaccion)
        {
            if (refaccion.CodigoRefaccion <= 0)
                return "Seleccione un registro válido";

            string validacion = Validar(refaccion);
            if (validacion != "OK")
                return validacion;

            try
            {
                repo.Modificar(refaccion);
                return "OK";
            }
            catch (Exception ex)
            {
                return "Error al modificar: " + ex.Message;
            }
        }

        // Elimina (desactiva) una refacción del sistema.
        // Si la refacción está siendo utilizada en alguna orden de servicio, se impide la eliminación.
        // Parámetros:
        //   id: Identificador de la refacción a eliminar.
        // Retorna: Una cadena que indica el resultado de la operación:
        //          "OK" si la eliminación fue exitosa,
        //          un mensaje de error si el ID no es válido,
        //          o un mensaje específico si la refacción está siendo utilizada (error de clave foránea).
        public string Eliminar(int id)
        {
            if (id <= 0)
                return "Seleccione un registro válido";

            try
            {
                repo.Eliminar(id);
                return "OK";
            }
            catch (MySqlException ex) when (ex.Number == 1451) // Error de FK
            {
                return "No se puede eliminar porque la refacción está siendo utilizada en órdenes de servicio.";
            }
            catch (Exception ex)
            {
                return "Error al eliminar: " + ex.Message;
            }
        }

        // Valida los datos de una refacción según las reglas de negocio establecidas.
        // Parámetros:
        //   r: Objeto Refaccion a validar.
        // Retorna: "OK" si la refacción supera todas las validaciones;
        //          de lo contrario, un mensaje de error que describe la primera validación fallida.
        private string Validar(Refaccion r)
        {
            if (r == null)
                return "Refacción inválida";

            if (string.IsNullOrWhiteSpace(r.Nombre))
                return "El nombre es obligatorio";

            if (string.IsNullOrWhiteSpace(r.Marca))
                return "La marca es obligatoria";

            if (r.PrecioUnitario <= 0)
                return "El precio debe ser mayor a 0";

            if (r.StockActual < 0)
                return "El stock actual no puede ser negativo";

            if (r.StockMinimo < 0)
                return "El stock mínimo no puede ser negativo";

            if (r.StockMinimo > r.StockActual)
                return "El stock mínimo no puede ser mayor que el stock actual";

            return "OK";
        }
    }
}
