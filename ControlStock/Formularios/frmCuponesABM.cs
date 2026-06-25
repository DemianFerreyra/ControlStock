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
    public partial class frmCuponesABM : Form
    {
        Cupon Cupon { get; set; }

        public frmCuponesABM(Cupon cupon = null)
        {
            InitializeComponent();
            if (cupon != null) Cupon = cupon;
            else Cupon = new Cupon();

            txtValor.KeyPress += SoloNumeros_KeyPress;
            cmbModo.DataSource = Enum.GetValues(typeof(Modo));

            //Asignacion de valores  
            txtTitulo.Text = Cupon.Nombre;
            txtDescripcion.Text = Cupon.Descripcion;
            cmbModo.SelectedItem = Cupon.Modo;
            txtValor.Text = Cupon.Valor.ToString();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Cupon.Nombre = txtTitulo.Text;
            Cupon.Descripcion = txtDescripcion.Text;
            Cupon.Valor = decimal.Parse(txtValor.Text);
            Cupon.Modo = (Modo)cmbModo.SelectedItem;


            List<Cupon> cupones = BaseDatos.Get().Cupones;
            Cupon CuponActual = cupones.FirstOrDefault(p => p.Id == Cupon.Id);
            if (CuponActual != null)
            {
                CuponActual = Cupon;
            }
            else
            {
                int nuevoId = cupones.Any()
    ? cupones.Max(p => p.Id) + 1
    : 1;
                Cupon.Id = nuevoId;

                cupones.Add(Cupon);
            }

            BaseDatos.Get().GuardarCupones(BaseDatos.Get().RutaBase);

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
    }
}
