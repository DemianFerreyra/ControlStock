using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Costify.Datos
{
    public class Cupon
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public Modo Modo { get; set; }
        public decimal Valor { get; set; }


    }

    public enum Modo
    {
        Multiplicado = 0,
        Porcentaje = 1
    }
}
