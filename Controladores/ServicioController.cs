using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TallerMecanico.Datos;
using TallerMecanico.Modelos;

namespace TallerMecanico.Controladores.SistemaTaller.Controllers
{
    // Controlador para la gestión de servicios.
    // Actúa como intermediario entre la vista y el repositorio,
    // aplicando validaciones de negocio y manejando excepciones.
    public class ServicioController
    {
        private ServicioRepository repo = new ServicioRepository();

        // Obtiene todos los servicios activos.
        // Retorna: Lista de objetos Servicio que representan los servicios activos.
        public List<Servicio> Listar()
        {
            return repo.ObtenerTodos();
        }

        // Obtiene un servicio por su ID.
        // Parámetros:
        //   id: Identificador del servicio (debe ser mayor que cero).
        // Retorna: El objeto Servicio correspondiente al ID proporcionado,
        //          o null si el ID no es válido o no existe el servicio.
        public Servicio ObtenerPorId(int id)
        {
            if (id <= 0)
                return null;

            return repo.ObtenerPorId(id);
        }

        // Crea un nuevo servicio después de validar los datos.
        // Parámetros:
        //   servicio: Objeto Servicio con los datos del servicio a crear.
        // Retorna: Una cadena que indica el resultado de la operación:
        //          "OK" si la creación fue exitosa,
        //          o un mensaje de error descriptivo si falla la validación o la operación en la base de datos.
        public string Crear(Servicio servicio)
        {
            string validacion = Validar(servicio);

            if (validacion != "OK")
                return validacion;

            try
            {
                repo.Agregar(servicio);
                return "OK";
            }
            catch (Exception ex)
            {
                return "Error al guardar: " + ex.Message;
            }
        }

        // Modifica un servicio existente.
        // Parámetros:
        //   servicio: Objeto Servicio con los datos actualizados.
        //              Debe incluir un ClaveServicio válido.
        // Retorna: Una cadena que indica el resultado de la operación:
        //          "OK" si la modificación fue exitosa,
        //          o un mensaje de error descriptivo si falla la validación o la operación en la base de datos.
        public string Editar(Servicio servicio)
        {
            if (servicio.ClaveServicio <= 0)
                return "Seleccione un registro válido";

            string validacion = Validar(servicio);

            if (validacion != "OK")
                return validacion;

            try
            {
                repo.Modificar(servicio);
                return "OK";
            }
            catch (Exception ex)
            {
                return "Error al modificar: " + ex.Message;
            }
        }

        // Elimina (desactiva) un servicio por su ID.
        // Parámetros:
        //   id: Identificador del servicio a eliminar.
        // Retorna: Una cadena que indica el resultado de la operación:
        //          "OK" si la eliminación fue exitosa,
        //          o un mensaje de error si el ID no es válido o falla la operación.
        public string Eliminar(int id)
        {
            if (id <= 0)
                return "Seleccione un registro válido";

            try
            {
                repo.Eliminar(id);
                return "OK";
            }
            catch (Exception ex)
            {
                return "Error al eliminar: " + ex.Message;
            }
        }

        // Valida los datos de un servicio según las reglas de negocio establecidas.
        // Parámetros:
        //   servicio: Objeto Servicio a validar.
        // Retorna: "OK" si el servicio supera todas las validaciones;
        //          de lo contrario, un mensaje de error que describe la primera validación fallida.
        private string Validar(Servicio servicio)
        {
            if (servicio == null)
                return "Servicio inválido";

            if (string.IsNullOrWhiteSpace(servicio.Nombre))
                return "El nombre es obligatorio";

            if (servicio.CostoBase <= 0)
                return "El costo debe ser mayor a 0";

            if (servicio.TiempoEstimado <= 0)
                return "El tiempo estimado debe ser mayor a 0";

            return "OK";
        }
    }
}

