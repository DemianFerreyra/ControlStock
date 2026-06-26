using ControlStock.Datos;
using Costify.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Costify.Formularios
{
    public partial class frmCuponesPedido : Form
    {
        private Pedido Pedido {  get; set; }


        public frmCuponesPedido(Pedido pedido)
        {
            InitializeComponent();
            Pedido = pedido;
            CargarCupones();
        }

        private void CargarCupones()
        {
            dgvCupones.Rows.Clear();
            List<Cupon> cupones = BaseDatos.Get().Cupones;
            List<Producto> productos = BaseDatos.Get().Productos
    .SelectMany(p => new[] { p }.Concat(p.Variantes))
    .ToList();

            foreach (KeyValuePair<int, string> cupon in Pedido.Cupones)
            {
                string cuponNombre = cupones.First(c => c.Id == cupon.Key).Nombre;
                List<int> productosAplicados = cupon.Value
                        .Split(',')
                        .Select(int.Parse)
                        .ToList();


                foreach (int producto in productosAplicados)
                {
                   string productoNombre = productos.First(p => p.Id == producto).Nombre;

                   int index = dgvCupones.Rows.Add(
                   cuponNombre,
                   productoNombre
                   );
                    dgvCupones.Rows[index].Tag = $"{cupon.Key},{producto}";
                }
               
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmCuponesPedidoABM frmCuponesPedidoABM = new frmCuponesPedidoABM(Pedido.Productos.Select(p => p.Key).ToList());
            DialogResult result = frmCuponesPedidoABM.ShowDialog();
            if (result == DialogResult.OK)
            {
                int idProducto = frmCuponesPedidoABM.ProductoSeleccionado;
                int idCupon = frmCuponesPedidoABM.CuponSeleccionado;

                if(idProducto == -10)
                {
                    if (Pedido.Cupones.TryGetValue(idCupon, out string productosAplicados)){
                        Pedido.Cupones[idCupon] = string.Join(",", Pedido.Productos.Select(p => p.Key));
                    }
                    else
                    {
                        Pedido.Cupones.Add(idCupon, string.Join(",", Pedido.Productos.Select(p => p.Key)));
                    }
                }
                else
                {
                    if (Pedido.Cupones.TryGetValue(idCupon, out string productosAplicados))
                    {
                        List<int> productos = productosAplicados
                            .Split(',')
                            .Select(int.Parse)
                            .ToList();

                        if (productos.Contains(idProducto))
                        {
                            MessageBox.Show("Este cupón ya está aplicado a ese producto.");
                            return;
                        }

                        productos.Add(idProducto);

                        Pedido.Cupones[idCupon] = string.Join(",", productos);
                    }
                    else
                    {
                        Pedido.Cupones.Add(idCupon, idProducto.ToString());
                    }
                }
                
                CargarCupones();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCupones.SelectedRows.Count > 0)
            {
                string[] cuponAplicado = ((string)dgvCupones.SelectedRows[0].Tag).Split(',');

                int idCupon = int.Parse(cuponAplicado[0]);
                int idProducto = int.Parse(cuponAplicado[1]);

                if (Pedido.Cupones.TryGetValue(idCupon, out string productosAplicados))
                {
                    List<int> productos = productosAplicados
                        .Split(',')
                        .Select(int.Parse)
                        .ToList();

                    if (productos.Contains(idProducto))
                    {
                        productos.Remove(idProducto);

                        if (productos.Count == 0)
                            Pedido.Cupones.Remove(idCupon);
                        else
                            Pedido.Cupones[idCupon] = string.Join(",", productos);
                    }
                }

                CargarCupones();
            }
        }
    }
}
