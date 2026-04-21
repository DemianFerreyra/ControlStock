using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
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
        public event EventHandler EliminarClick;
        Producto Producto { get; set; }

        public Cartas(Producto producto)
        {
            InitializeComponent();
            Producto= producto;

            Nombre = producto.Nombre;
            if (producto.Variantes.Count > 0)
            {
                if (producto.Variantes.Count > 1)
                    Precio = $"${producto.Variantes.Min(v => v.Precio).ToString("N2")} - ${producto.Variantes.Max(v => v.Precio).ToString("N2")}";
                else Precio = producto.Variantes[0].Precio.ToString("N2");
            }
            else Precio = producto.Precio.ToString("N2");
            //"$ " + producto.Precio.ToString("N2");
            Variantes = $"Variantes: {producto.Variantes.Count}";

            string imagen = producto.RutasImagenes.Count > 0 ? producto.RutasImagenes[0] : "";
            if (producto.RutasImagenes.Count > 0)
                imagen = producto.RutasImagenes[0];
            else if (producto.Variantes.FirstOrDefault(p => p.RutasImagenes.Count > 0) != null)
                imagen = producto.Variantes.FirstOrDefault(p => p.RutasImagenes.Count > 0).RutasImagenes[0];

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
        public string Variantes
        {
            get => lblVariantes.Text;
            set => lblVariantes.Text = value;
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

        private void pbImagen_Click(object sender, EventArgs e)
        {
            if(Producto.EsDigital && !string.IsNullOrWhiteSpace(Producto.RutaArchivo))
            {
                try
                {
                    if (File.Exists(Producto.RutaArchivo))
                    {
                        Process.Start("explorer.exe", $"/select,\"{Producto.RutaArchivo}\"");
                    }
                    else if (Directory.Exists(Producto.RutaArchivo))
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = Producto.RutaArchivo,
                            UseShellExecute = true
                        });
                    }
                    else
                    {
                        MessageBox.Show("La ruta no existe.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al abrir la ruta: " + ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EliminarClick?.Invoke(this, EventArgs.Empty);
        }
    }
}
