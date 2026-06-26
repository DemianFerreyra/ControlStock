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
    public partial class frmCuponesPedidoABM : Form
    {
        List<int> Productos {  get; set; }
        public int ProductoSeleccionado { get; private set; }
        public int CuponSeleccionado { get; private set; }


        public frmCuponesPedidoABM(List<int> productos)
        {
            InitializeComponent();
            Productos = productos;
        }

        private void frmCuponesPedidoABM_Load(object sender, EventArgs e)
        {
            Producto productoTodos = new Producto();
            productoTodos.Id = -10;
            productoTodos.Nombre = "Todos";

            List<Producto> productos = new List<Producto>();
            productos.Add(productoTodos);
            productos.AddRange(BaseDatos.Get().Productos
    .SelectMany(p => new[] { p }.Concat(p.Variantes))
    .Where(p => Productos.Contains(p.Id))
    .ToList());


            cmbProducto.DataSource = productos;
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "Id";

            List<Cupon> cupones = BaseDatos.Get().Cupones;

            cmbCupon.DataSource = cupones;
            cmbCupon.DisplayMember = "Nombre";
            cmbCupon.ValueMember = "Id";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            ProductoSeleccionado = (int)cmbProducto.SelectedValue;
            CuponSeleccionado = (int)cmbCupon.SelectedValue;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
