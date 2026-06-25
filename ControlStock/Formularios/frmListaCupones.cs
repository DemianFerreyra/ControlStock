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
    public partial class frmListaCupones : Form
    {
        public List<Cupon> Cupones { get; set; }
        public frmListaCupones()
        {
            InitializeComponent();
            CargarCupones();
        }

        private void CargarCupones()
        {
            dgvCupones.Rows.Clear();
            Cupones = BaseDatos.Get().Cupones;
            foreach (Cupon cupon in Cupones)
            {
                int index = dgvCupones.Rows.Add(
                    cupon.Nombre,
                    cupon.Valor
                    );
                dgvCupones.Rows[index].Tag = cupon.Id;
            }
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (dgvCupones.SelectedRows.Count > 0)
            {
                Cupon cupon = Cupones.FirstOrDefault(d => d.Id == (int)dgvCupones.SelectedRows[0].Tag);
                Cupones.Remove(cupon);
                BaseDatos.Get().GuardarCupones(BaseDatos.Get().RutaBase);
                CargarCupones();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvCupones.SelectedRows.Count > 0)
            {
                Cupon cupon = Cupones.FirstOrDefault(d => d.Id == (int)dgvCupones.SelectedRows[0].Tag);
                frmCuponesABM frmCuponesABM = new frmCuponesABM(cupon);
                DialogResult result = frmCuponesABM.ShowDialog();
                if (result == DialogResult.OK)
                {
                    CargarCupones();
                }
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmCuponesABM frmCuponesABM = new frmCuponesABM();
            DialogResult result = frmCuponesABM.ShowDialog();
            if (result == DialogResult.OK)
            {
                CargarCupones();
            }
        }
    }
}
