using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerMecanico
{
    /// Representa una refacción o repuesto utilizado en el taller.
    public class Refaccion
    {
        public int CodigoRefaccion { get; set; }
        public string Nombre { get; set; }
        public string Marca { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public string Proveedor { get; set; }
    }
}

