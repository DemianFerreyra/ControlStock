using ControlStock.Datos;
using ControlStock.Formularios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlStock
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CargarListaProductos();
        }


        #region Metodos Publicos
        public void CargarListaProductos()
        {
            flowLayoutPanel1.Controls.Clear();

            foreach (Producto producto in BaseDatos.Get().Productos)
            {
                Cartas card = new Cartas(producto);
                card.AgregarClick += (s, e) =>
                {
                    AgregarProductoAlCarrito(producto);
                };

                flowLayoutPanel1.Controls.Add(card);
            }
        }
        #endregion
        #region Metodos Privados
        private void AgregarProductoAlCarrito(Producto producto)
        {
            foreach (DataGridViewRow row in dgvPedido.Rows)
            {
                if (row.Cells["Nombre"].Value?.ToString() == producto.Nombre)
                {
                    int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                    row.Cells["Cantidad"].Value = cantidad + 1;
                    return;
                }
            }

            int index = dgvPedido.Rows.Add(
                !string.IsNullOrWhiteSpace(producto.RutaImagen) ? Image.FromFile(producto.RutaImagen) : null,
                producto.Nombre,
                1,
                "Eliminar"
            );
            dgvPedido.Rows[index].Tag = producto;
        }
        #endregion
        #region Metodos formulario
        private void dgvPedido_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPedido.Columns[e.ColumnIndex].Name == "Quitar")
            {
                dgvPedido.Rows.RemoveAt(e.RowIndex);
            }
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductosABM frmProductoABM = new ProductosABM();
            DialogResult result = frmProductoABM.ShowDialog();
            if (result == DialogResult.OK){
                CargarListaProductos();
            }
        }

        private void btnFinalizarPedido_Click(object sender, EventArgs e)
        {
            lblPrecio.Text = "Precio:";
            txtObservaciones.Clear();
            dgvPedido.Rows.Clear();
        }
        #endregion

        private void dependenciasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListaDependencias frmListaDependencias = new frmListaDependencias();
            frmListaDependencias.ShowDialog();
        }
    }
}
