using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ControlStock.Datos
{
    public class Pedido
    {
        public string Id { get; set; }
        public Dictionary<int, int> Productos { get; set; } //id, cantidad
        public string Observaciones {  get; set; }
        public decimal Precio { get; set; }

        public Pedido()
        {
            Random random = new Random();
            Id = $"{random.Next(50000)}";
            Productos = new Dictionary<int, int>();
        }
    }
}
