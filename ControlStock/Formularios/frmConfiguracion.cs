using ControlStock.Datos;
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

namespace ControlStock.Formularios
{
    public partial class frmConfiguracion : Form
    {
        ConfiguracionEmpresa Configuracion { get; set; }
        public frmConfiguracion()
        {
            InitializeComponent();
            Configuracion = BaseDatos.Get().ConfiguracionEmpresa;
            if (Configuracion != null)
            {
                txtNombre.Text = Configuracion.Nombre;
                if (!string.IsNullOrWhiteSpace(Configuracion.Imagen) && File.Exists(Configuracion.Imagen))
                {
                    pbImagen.Image = Image.FromFile(Configuracion.Imagen);
               
                }
                chkTicket.Checked = Configuracion.GeneraTickets;
                chkGuardaCopiaImagen.Checked = Configuracion.GuardaCopiaImagenes;
            }
            else Configuracion = new ConfiguracionEmpresa();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Configuracion.Nombre = txtNombre.Text;
            Configuracion.GeneraTickets = chkTicket.Checked;
            Configuracion.GuardaCopiaImagenes = chkGuardaCopiaImagen.Checked;
            BaseDatos.Get().ConfiguracionEmpresa = Configuracion;

            BaseDatos.Get().GuardarConfiguracion(BaseDatos.Get().RutaBase);
            this.Close();
        }

        private void pbImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imagenes (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|Todos los archivos (*.*)|*.*";

            DialogResult result = ofd.ShowDialog();
            if (result == DialogResult.OK)
            {
                pbImagen.Image = Image.FromFile(ofd.FileName);
                Configuracion.Imagen = ofd.FileName;
            }
        }
    }
}
