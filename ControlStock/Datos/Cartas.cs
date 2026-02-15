using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlStock.Datos
{
    public partial class Cartas : UserControl
    {
        public event EventHandler AgregarClick;
        Producto Producto { get; set; }

        public Cartas(Producto producto)
        {
            InitializeComponent();
            Producto= producto;

            Nombre = producto.Nombre;
            Precio = "$ " + producto.Precio.ToString("N2");

            string imagen = producto.RutasImagenes.Count > 0 ? producto.RutasImagenes[0] : "";

            if (!string.IsNullOrWhiteSpace(imagen) && File.Exists(imagen))
                Imagen = Image.FromFile(imagen);
        }
        public string Nombre
        {
            get => lblNombre.Text;
            set => lblNombre.Text = value;
        }

        public string Precio
        {
            get => lblPrecio.Text;
            set => lblPrecio.Text = value;
        }

        public Image Imagen
        {
            get => pbImagen.Image;
            set => pbImagen.Image = value;
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            AgregarClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            ProductosABM frmProductoABM = new ProductosABM(Producto);

            Form1 frm = Application.OpenForms["Form1"] as Form1;
            DialogResult result = frmProductoABM.ShowDialog();
            if (result == DialogResult.OK)
            {
                frm.CargarListaProductos();
            }
        }
    }
}
