using ControlStock.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlStock
{
    public partial class frmDependenciasABM : Form
    {
        Dependencia Dependencia { get; set; }

        public frmDependenciasABM(Dependencia dependencia = null)
        {
            InitializeComponent();
            if(dependencia != null) Dependencia = dependencia;
            else Dependencia = new Dependencia();

            txtPrecio.KeyPress += SoloNumeros_KeyPress;
            cmbUnidad.DataSource = Enum.GetValues(typeof(Unidad));

            //Asignacion de valores 
            txtTitulo.Text = Dependencia.Nombre;
            txtDescripcion.Text = Dependencia.Descripcion; 
            cmbUnidad.SelectedItem = Dependencia.Unidad;
            if (Dependencia.RutaImagen != null && File.Exists(Dependencia.RutaImagen))
            {
                pbImagen.Image = Image.FromFile(Dependencia.RutaImagen);
            }
            txtPrecio.Text = Dependencia.Precio.ToString();
        }

        private void btnImagen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Seleccionar imagen";
                ofd.Filter = "Archivos de Imagen|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Multiselect = false;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pbImagen.Image = Image.FromFile(ofd.FileName);
                    Dependencia.RutaImagen = ofd.FileName;
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Dependencia.Nombre = txtTitulo.Text;
            Dependencia.Descripcion = txtDescripcion.Text;
            Dependencia.Precio = decimal.Parse(txtPrecio.Text);
            Dependencia.Unidad = (Unidad)cmbUnidad.SelectedItem;
            Dependencia.Fecha = DateTime.Now;


            List<Dependencia> dependencias = BaseDatos.Get().Dependencias;
            Dependencia dependenciaActual = dependencias.FirstOrDefault(p => p.Id == Dependencia.Id);
            if (dependenciaActual != null)
            {
                dependenciaActual = Dependencia;
            }
            else
            {
                int nuevoId = dependencias.Any()
    ? dependencias.Max(p => p.Id) + 1
    : 1;
                Dependencia.Id = nuevoId;

                dependencias.Add(Dependencia);
            }
            
            BaseDatos.Get().GuardarDependencias(BaseDatos.Get().RutaBase);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
    !char.IsDigit(e.KeyChar) &&
    e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void frmDependenciasABM_Load(object sender, EventArgs e)
        {

        }
    }
}
