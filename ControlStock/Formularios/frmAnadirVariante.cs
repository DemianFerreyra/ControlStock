using ControlStock.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControlStock.Formularios
{
    public partial class frmAnadirVariante : Form
    {
        Producto producto { get; set; }
        public int ProductoSeleccionado { get; set; }
        public frmAnadirVariante(Producto _producto)
        {
            InitializeComponent();
            producto = _producto;
            comboBox1.DataSource = producto.Variantes;
            comboBox1.DisplayMember = "Nombre"; 
            comboBox1.ValueMember = "Id"; 
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var varianteSeleccionada = (Producto)comboBox1.SelectedItem;
            ProductoSeleccionado = (int)comboBox1.SelectedValue;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
