using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerMecanico.Modelos
{
    /// Representa un servicio ofrecido en el taller.
    public class Servicio
    {
        public int ClaveServicio { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal CostoBase { get; set; }
        public decimal TiempoEstimado { get; set; } 
    }
}
