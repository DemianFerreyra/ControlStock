using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlStock.Datos
{
    public class Dependencia
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public string RutaImagen { get; set; }
        public Unidad Unidad { get; set; }
        public DateTime Fecha { get; set; } 
    }
}
