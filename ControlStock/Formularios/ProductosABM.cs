using ControlStock.Datos;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace ControlStock
{
    public partial class ProductosABM : Form
    {
        Producto Producto { get; set; }
        private int indiceImagen { get; set; }
        private bool esVariante { get; set; }
        private List<string> imagenes { get; set; }

        #region Inicializacion
        public ProductosABM(Producto producto = null, bool _esVariante = false)
        {
            if(producto != null)
            {
                Producto copia = producto.Clonar(_esVariante);
                producto = copia;
            }


            InitializeComponent();
            //if (producto?.Variantes != null && producto?.Variantes.Count > 0)
            //{
            //    dgvDependencias.Enabled = false;
            //    txtPrecio.Enabled = false;
            //    txtMultiplicador.Enabled = false;
            //}
            if (_esVariante)
            {
                esVariante = _esVariante;
                btnAgregarVariante.Enabled = false;
            }
            indiceImagen = 0;
            UnidadDependencia.DataSource = Enum.GetValues(typeof(Unidad));
            UnidadDependencia.ValueType = typeof(Unidad);
            if (producto != null) Producto = producto;
            else
            {
                Producto = new Producto();
                BaseDatos.Get().ConfiguracionEmpresa.UltimoIndice++;
                Producto.Id = BaseDatos.Get().ConfiguracionEmpresa.UltimoIndice;
                BaseDatos.Get().GuardarConfiguracion(BaseDatos.Get().RutaBase);
            }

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
                bool cargada = Producto.Dependencias.Any(d => d.Id == dependencia.Id);
                if(cargada && Producto.Dependencias.First(d => d.Id == dependencia.Id).Fecha != DateTime.MinValue && dependencia.Fecha != DateTime.MinValue && Producto.Dependencias.First(d => d.Id == dependencia.Id).Fecha < dependencia.Fecha)
                {
                    lblAviso.Text += $"La dependencia {dependencia.Nombre} cambio de precio. Revisar {Environment.NewLine}";
                }


                int index = dgvDependencias.Rows.Add(
                cargada,
                dependencia.Nombre,
                cargada ? Producto.Dependencias.FirstOrDefault(d => d.Id == dependencia.Id).Unidad : Unidad.Unidad,
                cargada ? Producto.Dependencias.FirstOrDefault(d => d.Id == dependencia.Id).Gasto : 0
            );
                dgvDependencias.Rows[index].Tag = dependencia.Id;
            }

            //Asignacion de valores 
            txtTitulo.Text = Producto.Nombre;
            txtDescripcion.Text = Producto.Descripcion;
            txtRutaArchivo.Text = Producto.RutaArchivo;

            imagenes = new List<string>();
            //string imagen = "";
            if (Producto.RutasImagenes?.Count > 0 && Producto.Variantes.Count == 0)
            {
                imagenes = Producto.RutasImagenes.ToList();
                //imagen = producto.RutasImagenes[0];
            }
            else if (Producto.Variantes?.FirstOrDefault(p => p.RutasImagenes.Count > 0) != null)
            {
                imagenes = Producto.Variantes.SelectMany(p => p.RutasImagenes).ToList();
                //imagen = producto.Variantes.FirstOrDefault(p => p.RutasImagenes.Count > 0).RutasImagenes[0];
            }

            if (imagenes.Count > 0 && System.IO.File.Exists(imagenes[0]))
            {
                pbImagen.Image = Image.FromFile(imagenes[0]);
            }
            txtPrecio.Text = Producto.Precio.ToString();
            txtMultiplicador.Text = Producto.Multiplicador.ToString();
            txtCodigo.Text = Producto.CodigoInterno.ToString();
            chkEsDigital.Checked = Producto.EsDigital;
            ActualizarVariantes();



            decimal gasto = Producto.ObtenerGasto();
            if(Producto.Precio == 0) txtPrecio.Text = gasto.ToString("N2");
            lblGasto.Text = $"Gasto: {gasto.ToString("N2")}$";
            lblPrecioRecomendado.Text = $"Precio recomendado: {(gasto * Producto.Multiplicador).ToString("N2")}$";
            lblCantidadImagenes.Text = $"Imagenes:{Environment.NewLine}{imagenes.Count}";
        }
        #endregion
        #region Metodos privados
        private void ActualizarVariantes()
        {
            dgvVariantes.Rows.Clear();
            foreach (Producto variante in Producto.Variantes)
            {
                int index = dgvVariantes.Rows.Add(
                    variante.Nombre,
                    variante.Precio,
                    "Ver producto",
                    "Eliminar",
                    "Duplicar"
                    );
                dgvVariantes.Rows[index].Tag = variante.Id;
            }

            if (Producto.RutasImagenes?.Count > 0 && Producto.Variantes.Count == 0)
            {
                imagenes = Producto.RutasImagenes.ToList();
                indiceImagen = 0;
                //imagen = producto.RutasImagenes[0];
            }
            else if (Producto.Variantes?.FirstOrDefault(p => p.RutasImagenes.Count > 0) != null)
            {
                imagenes = Producto.Variantes.SelectMany(p => p.RutasImagenes).ToList();
                indiceImagen = 0;
                //imagen = producto.Variantes.FirstOrDefault(p => p.RutasImagenes.Count > 0).RutasImagenes[0];
            }
        }
        #endregion
        #region clicks

        private void btnImagen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Seleccionar imagen";
                ofd.Filter = "Archivos de Imagen|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Multiselect = true;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pbImagen.Image = Image.FromFile(ofd.FileName);
                    foreach (string rutaOriginal in ofd.FileNames)
                    {
                        string rutaFinal = rutaOriginal;
                        imagenes.Add(rutaFinal);
                        Producto.RutasImagenes.Add(rutaFinal);
                    }
                    lblCantidadImagenes.Text = $"Imagenes:{Environment.NewLine}{imagenes.Count}";
                }
            }
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var culture = new CultureInfo("es-AR");
            Producto.Nombre = txtTitulo.Text;
            Producto.Descripcion = txtDescripcion.Text;
            Producto.RutaArchivo = txtRutaArchivo.Text;
            Producto.EsDigital = chkEsDigital.Checked;
            Producto.Precio = decimal.Parse(txtPrecio.Text, NumberStyles.Any, culture);
            //Producto.Unidad = (Unidad)cmbUnidad.SelectedItem;
            Producto.Multiplicador = Decimal.Parse(txtMultiplicador.Text);
            Producto.CodigoInterno = Int32.Parse(txtCodigo.Text);
            Producto.Tags = chkListTags.CheckedItems.Cast<string>().ToList();


            List<string> rutasNuevas = new List<string>();
            foreach(string imagen in imagenes)
            {
                string rutaFinal = imagen;
                var config = BaseDatos.Get().ConfiguracionEmpresa;
                string rutaBase = BaseDatos.Get().RutaBase;


                if (config.GuardaCopiaImagenes)
                {
                    string rutaOriginalFull = Path.GetFullPath(imagen);
                    string rutaBaseFull = Path.GetFullPath(Path.Combine(rutaBase, "Productos"));
                    if (!rutaOriginalFull.StartsWith(rutaBaseFull, StringComparison.OrdinalIgnoreCase))
                    {
                        string nombreArchivo = Path.GetFileName(rutaOriginalFull);
                        string extension = Path.GetExtension(nombreArchivo);
                        int contador = 1;
                        rutaFinal = Path.Combine(
                                rutaBaseFull,
                                $"{Producto.Nombre}_{contador}{extension}"
                            );

                        while (System.IO.File.Exists(rutaFinal))
                        {
                            extension = Path.GetExtension(nombreArchivo);

                            rutaFinal = Path.Combine(
                                rutaBaseFull,
                                $"{Producto.Nombre}_{contador}{extension}"
                            );

                            contador++;
                        }

                        System.IO.File.Copy(rutaOriginalFull, rutaFinal);
                    }
                }
                rutasNuevas.Add(rutaFinal);
            }
            imagenes.Clear();
            Producto.RutasImagenes.Clear();
            Producto.RutasImagenes.AddRange(rutasNuevas);
            imagenes.AddRange(rutasNuevas);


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
                        decimal.TryParse(fila.Cells["Cantidad"].Value.ToString(), NumberStyles.Any, culture, out cantidad);

                    if(!Producto.Dependencias.Any(d => d.Id == (int)fila.Tag))
                    {
                        Dependencia dep = BaseDatos.Get().Dependencias.First(d => d.Id == (int)fila.Tag);

                        DependenciaUso dependencia = new DependenciaUso();
                        dependencia.Id = (int)fila.Tag;
                        dependencia.Unidad = (Unidad)fila.Cells["UnidadDependencia"].Value;
                        dependencia.Gasto = cantidad;
                        dependencia.Fecha = DateTime.Now;
                        dependencia.GastoPrecio = Unidades.CalcularGastoPorUnidad(dependencia.Unidad, dep.Unidad, dep.Precio, dependencia.Gasto);
                        Producto.Dependencias.Add(dependencia);
                    }
                }
            }

            if (esVariante)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            List<Producto> productos = BaseDatos.Get().Productos;
            Producto productoActual = productos.FirstOrDefault(p => p.Id == Producto.Id);
            if (productoActual != null)
            {
                int index = productos.IndexOf(productoActual);
                productos[index] = Producto;
            }
            else
            {
                BaseDatos.Get().ConfiguracionEmpresa.UltimoIndice++;
                int nuevoId = BaseDatos.Get().ConfiguracionEmpresa.UltimoIndice;
                Producto.Id = nuevoId;
                productos.Add(Producto);
                BaseDatos.Get().GuardarConfiguracion(BaseDatos.Get().RutaBase);
            }

                           
            BaseDatos.Get().GuardarProductos(BaseDatos.Get().RutaBase);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void btnRuta_Click(object sender, EventArgs e)
        {
            if (chkEsDirectorio.Checked)
            {
                using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                {
                    fbd.Description = "Seleccionar directorio";

                    if (fbd.ShowDialog() == DialogResult.OK)
                    {
                        txtRutaArchivo.Text = fbd.SelectedPath;
                        Producto.RutaArchivo = fbd.SelectedPath;
                    }
                }
            }
            else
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
        }
        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (indiceImagen + 1 >= 0 && imagenes.Count > indiceImagen + 1)
            {
                indiceImagen++;
                pbImagen.Image = Image.FromFile(imagenes[indiceImagen]);
            }
        }
        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (indiceImagen - 1 >= 0 && imagenes.Count > indiceImagen - 1)
            {
                indiceImagen--;
                pbImagen.Image = Image.FromFile(imagenes[indiceImagen]);
            }
        }
        private void btnBorrarImagenes_Click(object sender, EventArgs e)
        {
            pbImagen.Image = null;
            Producto.RutasImagenes.Clear();
            imagenes.Clear();

            imagenes = new List<string>();
            if (Producto.RutasImagenes.Count > 0 && Producto.Variantes.Count == 0)
                imagenes = Producto.RutasImagenes.ToList();
            else if (Producto.Variantes.FirstOrDefault(p => p.RutasImagenes.Count > 0) != null)
                imagenes = Producto.Variantes.SelectMany(p => p.RutasImagenes).ToList();

            if (imagenes.Count > 0 && System.IO.File.Exists(imagenes[0]))
            {
                pbImagen.Image = Image.FromFile(imagenes[0]);
            }

            lblCantidadImagenes.Text = $"Imagenes:{Environment.NewLine}{imagenes.Count}";
        }
        private void btnAgregarVariante_Click(object sender, EventArgs e)
        {
            Producto variante = new Producto();
            BaseDatos.Get().ConfiguracionEmpresa.UltimoIndice++;
            variante.Id = BaseDatos.Get().ConfiguracionEmpresa.UltimoIndice;
            BaseDatos.Get().GuardarConfiguracion(BaseDatos.Get().RutaBase);

            variante.Dependencias = Producto.Dependencias;
            variante.Tags = Producto.Tags;
            variante.EsDigital = Producto.EsDigital;
            variante.Multiplicador = Producto.Multiplicador;
            variante.Precio = Producto.Precio;
            variante.RutaArchivo = Producto.RutaArchivo;
            variante.Variantes = Producto.Variantes;

            ProductosABM frmVariante = new ProductosABM(variante, true);
            DialogResult result = frmVariante.ShowDialog();
            if (result == DialogResult.OK)
            {
                frmVariante.Producto.Variantes = new List<Producto>();
                Producto.Variantes.Add(frmVariante.Producto);
                dgvVariantes.Rows.Clear();
                ActualizarVariantes();
            }
        }
        private void dgvVariantes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvVariantes.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                var row = dgvVariantes.Rows[e.RowIndex];
                int id = (int)row.Tag;
                Producto variante = Producto.Variantes.First(v => v.Id == id);
                if(dgvVariantes.Columns[e.ColumnIndex].Name == "clBorrar")
                {
                    Producto.Variantes.Remove(variante);
                    ActualizarVariantes();
                    return;
                }
                if (dgvVariantes.Columns[e.ColumnIndex].Name == "clDuplicar")
                {
                    variante = variante.Clonar();
                    BaseDatos.Get().ConfiguracionEmpresa.UltimoIndice++;
                    variante.Id = BaseDatos.Get().ConfiguracionEmpresa.UltimoIndice;
                    Producto.Variantes.Add(variante);
                }


                variante.Variantes = Producto.Variantes.Where(v => v.Id != id).ToList();
                ProductosABM frmVariante = new ProductosABM(variante, true);
                DialogResult result = frmVariante.ShowDialog();
                if (result == DialogResult.OK)
                {
                    variante.Variantes = new List<Producto>();
                    Producto.Variantes[Producto.Variantes.IndexOf(variante)] = frmVariante.Producto;
                    ActualizarVariantes();
                }
            }
        }
        #endregion
        #region otros metodos formulario
        private void chkEsDigital_CheckedChanged(object sender, EventArgs e)
        {
            if (chkEsDigital.Checked)
            {
                chkEsDigital.Checked = true;
                txtRutaArchivo.Enabled = true;
                btnRuta.Enabled = true;
            }
            else if(!chkEsDigital.Checked)
            {
                chkEsDirectorio.Checked = false;
                txtRutaArchivo.Enabled = false;
            }
            else if (!chkEsDigital.Checked && !chkEsDirectorio.Checked)
            {
                txtRutaArchivo.Enabled = false;
                btnRuta.Enabled = false;
            }
        }
        private void dgvDependencias_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvDependencias.CurrentCell.ColumnIndex == 3) 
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
        private void dgvDependencias_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            List<Dependencia> dependencias = BaseDatos.Get().Dependencias;

            var culture = new CultureInfo("es-AR");
            if (e.RowIndex < 0)
                return;

            if (dgvDependencias.Columns[e.ColumnIndex].Name == "UnidadDependencia")
            {
                if (Producto.Dependencias.Any(d => d.Id == (int)dgvDependencias.Rows[e.RowIndex].Tag))
                {
                    var dependencia = Producto.Dependencias
                        .First(d => d.Id == (int)dgvDependencias.Rows[e.RowIndex].Tag);

                    dependencia.Unidad = (Unidad)dgvDependencias.Rows[e.RowIndex]
                        .Cells["UnidadDependencia"].Value;
                }
            }
            if (dgvDependencias.Columns[e.ColumnIndex].Name == "Seleccionado")
            {
                bool valor = Convert.ToBoolean(
                    dgvDependencias.Rows[e.RowIndex].Cells["Seleccionado"].Value
                );

                DependenciaUso dependencia = new DependenciaUso();
                dependencia.Id = (int)dgvDependencias.Rows[e.RowIndex].Tag;
                dependencia.Unidad = (Unidad)dgvDependencias.Rows[e.RowIndex].Cells["UnidadDependencia"].Value;
                dependencia.Gasto = decimal.Parse(dgvDependencias.Rows[e.RowIndex].Cells["Cantidad"].Value.ToString(), NumberStyles.Any, culture);
                dependencia.Fecha = DateTime.Now;

                Dependencia dep = dependencias.FirstOrDefault(d => d.Id == dependencia.Id);

                decimal gastoNuevo = Unidades.CalcularGastoPorUnidad(
                           dependencia.Unidad,
                           dep.Unidad,
                           dep.Precio,
                           dependencia.Gasto
                       );

                dependencia.GastoPrecio = gastoNuevo;
                if (valor)
                    Producto.Dependencias.Add(dependencia);
                else
                {
                    var existente = Producto.Dependencias
                        .FirstOrDefault(d => d.Id == dependencia.Id);

                    if (existente != null)
                        Producto.Dependencias.Remove(existente);
                }
            }
            if (dgvDependencias.Columns[e.ColumnIndex].Name == "Cantidad")
            {
                if (Producto.Dependencias.Any(d => d.Id == (int)dgvDependencias.Rows[e.RowIndex].Tag))
                {
                    DependenciaUso dependencia = Producto.Dependencias.FirstOrDefault(d => d.Id == (int)dgvDependencias.Rows[e.RowIndex].Tag);

                    if (dgvDependencias.Rows[e.RowIndex].Cells["Cantidad"].Value == null)
                    {
                        dependencia.Gasto = 0m;
                        dependencia.GastoPrecio = 0m;
                    }
                    else
                    {
                        Dependencia dep = dependencias.FirstOrDefault(d => d.Id == dependencia.Id);

                        dependencia.Gasto = decimal.Parse(dgvDependencias.Rows[e.RowIndex].Cells["Cantidad"].Value?.ToString(), NumberStyles.Any, culture);
                        decimal gastoNuevo = Unidades.CalcularGastoPorUnidad(
                                   dependencia.Unidad,
                                   dep.Unidad,
                                   dep.Precio,
                                   dependencia.Gasto
                               );
                        dependencia.GastoPrecio = gastoNuevo;
                    }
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
        private void dgvDependencias_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }    
        private void chkEsDirectorio_CheckedChanged(object sender, EventArgs e)
        {
            if (chkEsDirectorio.Checked)
            {
                chkEsDigital.Checked = true;
                chkEsDirectorio.Checked = true;
                txtRutaArchivo.Enabled = true;
                btnRuta.Enabled = true;
            }
            else if(!chkEsDigital.Checked && !chkEsDirectorio.Checked)
            {
                txtRutaArchivo.Enabled = false;
                btnRuta.Enabled = false;
            }
        }
        private void txtMultiplicador_TextChanged(object sender, EventArgs e)
        {
            var culture = new CultureInfo("es-AR");
            decimal.TryParse(txtMultiplicador.Text, NumberStyles.Any, culture, out decimal result);
            Producto.Multiplicador = result != 0 ? result : Producto.Multiplicador;

            decimal gasto = Producto.ObtenerGasto();
            if (Producto.Precio == 0) txtPrecio.Text = gasto.ToString("N2");
            lblGasto.Text = $"Gasto: {gasto.ToString("N2")}$";
            lblPrecioRecomendado.Text = $"Precio recomendado: {(gasto * Producto.Multiplicador).ToString("N2")}$";
        }
        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            Producto copia = Producto.Clonar(esVariante);

            Producto.ActualizarPrecios(out string mensaje);
            if (mensaje.Length > 0)
            {
                DialogResult resultado = MessageBox.Show($"{mensaje} Desea actualizarlos?", "Cambio de precios", MessageBoxButtons.YesNoCancel);
                if(resultado == DialogResult.Yes)
                {

                    decimal gastoProducto = Producto.ObtenerGasto();
                    //Producto.Precio = gastoProducto;
                    if (Producto.Precio == 0) txtPrecio.Text = gastoProducto.ToString("N2");
                    lblGasto.Text = $"Gasto: {gastoProducto.ToString("N2")}$";
                    lblPrecioRecomendado.Text = $"Precio recomendado: {(gastoProducto * Producto.Multiplicador).ToString("N2")}$";
                    txtPrecio.Text = Producto.Precio.ToString("N2");
                    lblAviso.Text = "Aviso:";
                    ActualizarVariantes();


                    MessageBox.Show("Se actualizaron los precios correctamente");
                }
                else
                {
                    Producto = copia;
                }
            }
        }
    }
}
