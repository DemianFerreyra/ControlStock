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
    public partial class ProductosABM : Form
    {
        Producto Producto { get; set; }

        public ProductosABM(Producto producto = null)
        {
            InitializeComponent();
            cmbUnidad.DataSource = Enum.GetValues(typeof(Unidad));
            if (producto != null)
            {
                Producto = producto;
                cmbUnidad.SelectedItem = Producto.Unidad;
            }
            else Producto = new Producto();

            txtPrecio.KeyPress += SoloNumeros_KeyPress;
            txtMultiplicador.KeyPress += SoloNumeros_KeyPress;
            txtCodigo.KeyPress += SoloNumeros_KeyPress;


            foreach (string tag in BaseDatos.Get().Tags)
            {
                int index = chkListTags.Items.Add(tag);

                if (Producto.Tags.Contains(tag)) chkListTags.SetItemChecked(index, true);
            }
            

            List<Dependencia> dependencias = BaseDatos.Get().Dependencias;

            foreach(Dependencia dependencia in dependencias)
            {
                bool cargada = Producto.Dependencias.ContainsKey(dependencia.Id);

                int index = dgvDependencias.Rows.Add(
                cargada,
                dependencia.Nombre,
                cargada ? Producto.Dependencias[dependencia.Id] : 0
            );
                dgvDependencias.Rows[index].Tag = dependencia.Id;
            }

            //Asignacion de valores 
            txtTitulo.Text = Producto.Nombre;
            txtDescripcion.Text = Producto.Descripcion;
            txtRutaArchivo.Text = Producto.RutaArchivo;
            if(Producto.RutaImagen != null && File.Exists(Producto.RutaImagen))
            {
                pbImagen.Image = Image.FromFile(Producto.RutaImagen);
            }
            txtPrecio.Text = Producto.Precio.ToString();
            txtMultiplicador.Text = Producto.Multiplicador.ToString();
            txtCodigo.Text = Producto.CodigoInterno.ToString();
            chkEsDigital.Checked = Producto.EsDigital;


            decimal gasto = Producto.ObtenerGasto();
            if(Producto.Precio == 0) txtPrecio.Text = gasto.ToString("N2");
            lblGasto.Text = $"Gasto: {gasto.ToString("N2")}$";
            lblPrecioRecomendado.Text = $"Precio recomendado: {(gasto * Producto.Multiplicador).ToString("N2")}$";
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
                    Producto.RutaImagen = ofd.FileName;
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Producto.Nombre = txtTitulo.Text;
            Producto.Descripcion = txtDescripcion.Text;
            Producto.RutaArchivo = txtRutaArchivo.Text;
            Producto.EsDigital = chkEsDigital.Checked;
            Producto.Precio = decimal.Parse(txtPrecio.Text);
            Producto.Unidad = (Unidad)cmbUnidad.SelectedItem;
            Producto.Precio = Decimal.Parse(txtPrecio.Text);
            Producto.Multiplicador = Decimal.Parse(txtMultiplicador.Text);
            Producto.CodigoInterno = Int32.Parse(txtCodigo.Text);
            Producto.Tags = chkListTags.CheckedItems.Cast<string>().ToList();

            foreach (DataGridViewRow fila in dgvDependencias.Rows)
            {
                if (fila.IsNewRow)
                    continue;

                bool seleccionado = false;

                if (fila.Cells[0].Value != null)
                    seleccionado = Convert.ToBoolean(fila.Cells[0].Value);


                if (seleccionado)
                {
                    decimal cantidad = 0m;

                    if (fila.Cells["Cantidad"].Value != null)
                        decimal.TryParse(fila.Cells["Cantidad"].Value.ToString(), out cantidad);

                    if(!Producto.Dependencias.ContainsKey((int)fila.Tag))
                        Producto.Dependencias.Add((int)fila.Tag, cantidad);
                }
            }

            List<Producto> productos = BaseDatos.Get().Productos;
            Producto productoActual = productos.FirstOrDefault(p => p.Id == Producto.Id);
            if (productoActual != null)
            {
                productoActual = Producto;
            }
            else
            {
                int nuevoId = productos.Any()
        ? productos.Max(p => p.Id) + 1
        : 1;
                Producto.Id = nuevoId;
                productos.Add(Producto);
            }

                

            
            BaseDatos.Get().GuardarProductos(BaseDatos.Get().RutaBase);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void chkEsDigital_CheckedChanged(object sender, EventArgs e)
        {
            if (chkEsDigital.Checked)
            {
                txtRutaArchivo.Enabled = true;
                btnRuta.Enabled = true;
            }
            else 
            { 
                txtRutaArchivo.Enabled = false; 
                btnRuta.Enabled = false;
            }
        }

        private void dgvDependencias_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvDependencias.CurrentCell.ColumnIndex == 2) 
            {
                TextBox tb = e.Control as TextBox;

                if (tb != null)
                {
                    tb.KeyPress -= SoloNumeros_KeyPress;
                    tb.KeyPress += SoloNumeros_KeyPress;
                }
                //CalcularPrecioRecomendado();
            }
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

        private void btnRuta_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Seleccionar archivo";
                ofd.Multiselect = false;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtRutaArchivo.Text = ofd.FileName;
                    Producto.RutaArchivo = ofd.FileName;
                }
            }
        }
        private void dgvDependencias_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvDependencias.Columns[e.ColumnIndex].Name == "Seleccionado")
            {
                bool valor = Convert.ToBoolean(
                    dgvDependencias.Rows[e.RowIndex].Cells["Seleccionado"].Value
                );
                if (valor) Producto.Dependencias.Add((int)dgvDependencias.Rows[e.RowIndex].Tag, decimal.Parse(dgvDependencias.Rows[e.RowIndex].Cells["Cantidad"].Value.ToString()));
                else Producto.Dependencias.Remove((int)dgvDependencias.Rows[e.RowIndex].Tag);
            }
            if (dgvDependencias.Columns[e.ColumnIndex].Name == "Cantidad")
            {
                if (Producto.Dependencias.ContainsKey((int)dgvDependencias.Rows[e.RowIndex].Tag))
                {
                    if(dgvDependencias.Rows[e.RowIndex].Cells["Cantidad"].Value == null)
                        Producto.Dependencias[(int)dgvDependencias.Rows[e.RowIndex].Tag] = 0m;
                    else
                        Producto.Dependencias[(int)dgvDependencias.Rows[e.RowIndex].Tag] = decimal.Parse(dgvDependencias.Rows[e.RowIndex].Cells["Cantidad"].Value?.ToString());
                }
            }

            decimal gasto = Producto.ObtenerGasto();
            if (Producto.Precio == 0) txtPrecio.Text = gasto.ToString("N2");
            lblGasto.Text = $"Gasto: {gasto.ToString("N2")}$";
            lblPrecioRecomendado.Text = $"Precio recomendado: {(gasto * Producto.Multiplicador).ToString("N2")}$";
        }

        private void dgvDependencias_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvDependencias.IsCurrentCellDirty)
            {
                dgvDependencias.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void cmbUnidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(Producto != null)
            {
                Producto.Unidad = (Unidad)cmbUnidad.SelectedItem;
                decimal gasto = Producto.ObtenerGasto();
                if (Producto.Precio == 0) txtPrecio.Text = gasto.ToString("N2");
                lblGasto.Text = $"Gasto: {gasto.ToString("N2")}$";
                lblPrecioRecomendado.Text = $"Precio recomendado: {(gasto * Producto.Multiplicador).ToString("N2")}$";
            }
        }
    }
}
