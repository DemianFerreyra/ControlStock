using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlStock.Datos
{
    public class ConfiguracionEmpresa
    {
        public string Nombre { get; set; }
        public string Imagen { get; set; }
        public bool GeneraTickets { get; set; }
        public bool GuardaCopiaImagenes { get; set; }
        public int UltimoIndice { get; set; }
    }
}
