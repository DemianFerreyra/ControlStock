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
    public partial class frmListaDependencias : Form
    {
        public List<Dependencia> Dependencias { get; set; }
        public frmListaDependencias()
        {
            InitializeComponent();           

            CargarDependencias();
        }

        private void CargarDependencias()
        {
            dgvDependencias.Rows.Clear();
            Dependencias = BaseDatos.Get().Dependencias;
            foreach (Dependencia dependencia in Dependencias)
            {
                int index = dgvDependencias.Rows.Add(
                     !string.IsNullOrWhiteSpace(dependencia.RutaImagen) ? Image.FromFile(dependencia.RutaImagen) : null,
                    dependencia.Nombre,
                    dependencia.Precio
                    );
                dgvDependencias.Rows[index].Tag = dependencia.Id;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmDependenciasABM frmDependenciasABM = new frmDependenciasABM();
            DialogResult result = frmDependenciasABM.ShowDialog();
            if (result == DialogResult.OK)
            {
                CargarDependencias();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvDependencias.SelectedRows.Count > 0)
            {
                Dependencia dependencia = Dependencias.FirstOrDefault(d => d.Id == (int)dgvDependencias.SelectedRows[0].Tag);
                frmDependenciasABM frmDependenciasABM = new frmDependenciasABM(dependencia);
                DialogResult result = frmDependenciasABM.ShowDialog();
                if (result == DialogResult.OK)
                {
                    CargarDependencias();
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDependencias.SelectedRows.Count > 0)
            {
                Dependencia dependencia = Dependencias.FirstOrDefault(d => d.Id == (int)dgvDependencias.SelectedRows[0].Tag);
                Dependencias.Remove(dependencia);
                BaseDatos.Get().GuardarDependencias(BaseDatos.Get().RutaBase);
                CargarDependencias();
            }
        }

        private void dgvDependencias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
