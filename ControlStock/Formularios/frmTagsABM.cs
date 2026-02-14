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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ControlStock
{
    public partial class frmTagsABM : Form
    {
        List<string> tags { get; set; }
        public frmTagsABM()
        {
            InitializeComponent();

            CargarLista();
        }

        private void CargarLista()
        {
            List<Producto> productos = BaseDatos.Get().Productos;
            tags = new List<string>();

            foreach (string tag in BaseDatos.Get().Tags)
            {
                int index = dgvTags.Rows.Add(
                    tag,
                   productos.Count(p => p.Tags.Contains(tag))
                    );
                dgvTags.Rows[index].Tag = tag;
                tags.Add(tag);
            }
        }

        private void dgvTags_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var row = dgvTags.Rows[e.RowIndex];

            // Solo reaccionamos si se editó la columna Tag
            if (dgvTags.Columns[e.ColumnIndex].Name != "Tag")
                return;

            var tag = row.Cells["Tag"].Value;

            if (tag == null)
            {
                row.Cells["CantidadProductos"].Value = 0;
                return;
            }

            int cantidad = BaseDatos.Get().Productos
                .Count(p => p.Tags.Contains(tag));

            row.Cells["CantidadProductos"].Value = cantidad;
            tags.Add(tag.ToString());
        }

        private void frmTagsABM_FormClosed(object sender, FormClosedEventArgs e)
        {
            BaseDatos.Get().Tags = tags;
            BaseDatos.Get().GuardarTags(BaseDatos.Get().RutaBase);
        }
    }
}
