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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace ControlStock
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            if (string.IsNullOrWhiteSpace(BaseDatos.Get().RutaBase))
            {
                MessageBox.Show(
    "La ruta base no está configurada.\n\n" +
    "Por favor, configure la clave 'RutaBase' en el archivo 'Costify.exe.config' para poder utilizar la aplicación.\n\n" +
    "Debe crear una carpeta para la base de datos y especificar su ruta en dicha configuración.",
    "Configuración requerida",
    MessageBoxButtons.OK,
    MessageBoxIcon.Warning
);
                Application.Exit();
            }

            try
            {
                BaseDatos.Get().LeerJson(BaseDatos.Get().RutaBase);
            }
            catch (Exception ex)
            {
                if(ex.Message.StartsWith("El archivo") || ex.Message.StartsWith("El directorio"))
                {
                    DialogResult resultado = MessageBox.Show(ex.Message + Environment.NewLine + "Desea crearlos?", "Error de ruta", MessageBoxButtons.YesNo);
                    if (resultado == DialogResult.Yes)
                    {
                        BaseDatos.Get().CrearRutas(BaseDatos.Get().RutaBase, out string error);
                        if(string.IsNullOrWhiteSpace(error))
                            BaseDatos.Get().LeerJson(BaseDatos.Get().RutaBase);
                        else
                            this.Close();
                    }
                    else this.Close();
                }
                else
                {
                    MessageBox.Show(ex.Message);
                    this.Close();
                }
            }
            pedido = new Pedido();
            ((DataGridViewImageColumn)dgvPedido.Columns["Imagen"]).ImageLayout =
DataGridViewImageCellLayout.Zoom;
            CargarListaProductos();
        }
        public Pedido pedido { get; set; }
        public int Pagina { get; set; }
        private int LimitePagina { get; set; } = 20;

        #region Metodos Publicos
        public void CargarListaProductos()
        {
            flowLayoutPanel1.Controls.Clear();

            int index = LimitePagina * Pagina;
            List<Producto> productos = BaseDatos.Get().Productos;
            if (!string.IsNullOrWhiteSpace(txtFiltro.Text)) productos = productos.Where(p =>
            p.Nombre.ToLower().Contains(txtFiltro.Text.ToLower()) ||
            p.Tags.Any(t => t.ToLower().Contains(txtFiltro.Text.ToLower())) ||
            p.CodigoInterno.ToString().Contains(txtFiltro.Text) ||
            p.Variantes.Any(v => v.Nombre.ToLower().Contains(txtFiltro.Text.ToLower())) ||
            p.Variantes.Any(t => t.Tags.Any(tag => tag.ToLower().Contains(txtFiltro.Text.ToLower()))) ||
            p.Variantes.Any(t => t.CodigoInterno.ToString().Contains(txtFiltro.Text))
        ).ToList();
            lblPaginas.Text = $"({(int)Math.Ceiling(productos.Count() / (double)LimitePagina)})";
            numPagina.Maximum = productos.Count() >= LimitePagina ? (int)Math.Ceiling(productos.Count() / (double)LimitePagina) : 1;

            int cantidad = Math.Min(LimitePagina, productos.Count - index);
            foreach (Producto producto in productos.GetRange(index, cantidad))
            {
                Cartas card = new Cartas(producto);
                card.AgregarClick += (s, e) =>
                {
                    var carta = (Control)s;
                    AgregarProductoAlCarrito(producto, carta);
                };
                card.EliminarClick += (s, e) =>
                {
                    EliminarProducto(producto);
                };

                flowLayoutPanel1.Controls.Add(card);
            }
        }
        #endregion
        #region Metodos Privados
        private void AgregarProductoAlCarrito(Producto producto, Control carta)
        {
            Producto productoSeleccionado = producto;
            if(producto.Variantes.Count > 0)
            {
                frmAnadirVariante frmAgregarVariantes = new frmAnadirVariante(producto);

                // Posición manual
                frmAgregarVariantes.StartPosition = FormStartPosition.Manual;

                // Obtener posición en pantalla de la carta
                var locationOnScreen = carta.PointToScreen(Point.Empty);

                // Ajustar posición (por ejemplo, al costado o centrado)
                frmAgregarVariantes.Location = new Point(
                    locationOnScreen.X + carta.Width / 2,
                    locationOnScreen.Y + carta.Height / 2
                );

                DialogResult result = frmAgregarVariantes.ShowDialog(this);
                if (result == DialogResult.OK)
                {
                    productoSeleccionado = producto.Variantes.First(v => v.Id == frmAgregarVariantes.ProductoSeleccionado);
                }
                else
                {
                    return;
                }
            }
            foreach (DataGridViewRow row in dgvPedido.Rows)
            {
                if (row.Cells["Nombre"].Value?.ToString() == productoSeleccionado.Nombre)
                {
                    int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                    row.Cells["Cantidad"].Value = cantidad + 1;
                    CalcularPrecio();
                    return;
                }
            }

            string imagen = productoSeleccionado.RutasImagenes.Count > 0 ? productoSeleccionado.RutasImagenes[0] : "";

            int index = dgvPedido.Rows.Add(
                !string.IsNullOrWhiteSpace(imagen) ? Image.FromFile(imagen) : null,
                productoSeleccionado.Nombre,
                1,
                "Eliminar"
            );
            dgvPedido.Rows[index].Tag = productoSeleccionado;
            CalcularPrecio();
        }
        private void EliminarProducto(Producto producto)
        {
            BaseDatos.Get().Productos.Remove(producto);
            CargarListaProductos();
        }
        private void CalcularPrecio()
        {
            pedido.Precio = 0;
            foreach (DataGridViewRow fila in dgvPedido.Rows)
            {
                if(fila.Tag != null)
                {
                    int cantidad = Int32.Parse(fila.Cells["Cantidad"].Value.ToString());
                    Producto prod = (Producto)fila.Tag;
                    pedido.Precio += prod.Precio * cantidad;
                }              
            }
            lblPrecio.Text = $"Precio: {pedido.Precio.ToString("N2")}";
        }
        #endregion
        #region Metodos formulario
        private void dgvPedido_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvPedido.Columns[e.ColumnIndex].Name == "Quitar" && pedido.Productos.Count > 0)
            {
                dgvPedido.Rows.RemoveAt(e.RowIndex);
                CalcularPrecio();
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
            foreach(DataGridViewRow fila in dgvPedido.Rows)
            {
                if (fila.Tag != null)
                {
                    int cantidad = Int32.Parse(fila.Cells["Cantidad"].Value.ToString());
                    Producto prod = (Producto)fila.Tag;
                    pedido.Productos.Add(prod.Id, cantidad);
                    pedido.Precio += prod.Precio * cantidad;
                }
            }
            pedido.Observaciones = txtObservaciones.Text;
            if(pedido.Productos.Count == 0)
            {
                MessageBox.Show($"Debe seleccionar al menos un producto para realizar el pedido.");
            }
            else
            {
                BaseDatos.Get().GuardarPedido(pedido, BaseDatos.Get().RutaBase);


                if (BaseDatos.Get().ConfiguracionEmpresa.GeneraTickets)
                {
                    try
                    {

                        TicketPrinter printer = new TicketPrinter(pedido);
                        //printer.Imprimir();
                        printer.Preview();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Pedido numero [{pedido.Id}] cerrado. Error al intentar imprimir ticket. {ex.Message}");
                    }
                }
                else MessageBox.Show($"Pedido numero [{pedido.Id}] cerrado.");
            }



            pedido = new Pedido();
            lblPrecio.Text = "Precio:";
            txtObservaciones.Clear();
            dgvPedido.Rows.Clear();
        }
        private void dependenciasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListaDependencias frmListaDependencias = new frmListaDependencias();
            frmListaDependencias.ShowDialog();
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            numPagina.Value = 1;
            CargarListaProductos();
        }
        private void tagsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTagsABM frmTags = new frmTagsABM();
            frmTags.ShowDialog();
        }
        private void configuracionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmConfiguracion frmConfiguracion = new frmConfiguracion();
            frmConfiguracion.ShowDialog();
        }
        private void registroToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            BaseDatos.Get().GuardarProductos(BaseDatos.Get().RutaBase);
        }

        private void numPagina_ValueChanged(object sender, EventArgs e)
        {
            Pagina = (int)numPagina.Value == 0 ? 1 : (int)numPagina.Value - 1;
            CargarListaProductos();
        }

        private void ayudaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAyuda frm = new frmAyuda();
            frm.ShowDialog(this);
        }
        #endregion

    }
}
