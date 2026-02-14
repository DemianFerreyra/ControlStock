using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlStock.Datos
{
    public class Pedido
    {
        public Dictionary<int, int> Productos { get; set; } //id, cantidad
        public string Observaciones {  get; set; }
        public decimal Precio { get; set; }


    }
}
