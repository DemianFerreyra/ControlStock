using Costify.Datos;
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
        public string Notas { get; set; }
        public decimal Precio { get; set; }
        public Dictionary<int, decimal> DescuentosCupones { get; set; } //idProducto, descuento
        public Dictionary<int, string> Cupones { get; set; } //idCupon, idProductos (separado por ,)

        public Pedido()
        {
            Random random = new Random();
            Id = $"{random.Next(50000)}";
            Productos = new Dictionary<int, int>();
            DescuentosCupones = new Dictionary<int, decimal>();
            Cupones = new Dictionary<int, string>();
        }
    }
}
