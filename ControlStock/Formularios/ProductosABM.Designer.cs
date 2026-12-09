namespace ControlStock
{
    partial class ProductosABM
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblCantidadImagenes = new System.Windows.Forms.Label();
            this.btnBorrarImagenes = new System.Windows.Forms.Button();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.btnSiguiente = new System.Windows.Forms.Button();
            this.btnImagen = new System.Windows.Forms.Button();
            this.pbImagen = new System.Windows.Forms.PictureBox();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtRutaArchivo = new System.Windows.Forms.TextBox();
            this.lblRutaArchivo = new System.Windows.Forms.Label();
            this.chkEsDigital = new System.Windows.Forms.CheckBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.chkListTags = new System.Windows.Forms.CheckedListBox();
            this.lblDependencias = new System.Windows.Forms.Label();
            this.dgvDependencias = new System.Windows.Forms.DataGridView();
            this.Seleccionado = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UnidadDependencia = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRuta = new System.Windows.Forms.Button();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblGasto = new System.Windows.Forms.Label();
            this.lblPrecioRecomendado = new System.Windows.Forms.Label();
            this.txtMultiplicador = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.chkEsDirectorio = new System.Windows.Forms.CheckBox();
            this.dgvVariantes = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.btnAgregarVariante = new System.Windows.Forms.Button();
            this.lblAviso = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.clNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clVer = new System.Windows.Forms.DataGridViewButtonColumn();
            this.clBorrar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.clDuplicar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImagen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDependencias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVariantes)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(378, 22);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(43, 16);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Titulo:";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel1.Controls.Add(this.lblCantidadImagenes);
            this.panel1.Controls.Add(this.btnBorrarImagenes);
            this.panel1.Controls.Add(this.btnAnterior);
            this.panel1.Controls.Add(this.btnSiguiente);
            this.panel1.Controls.Add(this.btnImagen);
            this.panel1.Controls.Add(this.pbImagen);
            this.panel1.Location = new System.Drawing.Point(15, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(290, 228);
            this.panel1.TabIndex = 1;
            // 
            // lblCantidadImagenes
            // 
            this.lblCantidadImagenes.AutoSize = true;
            this.lblCantidadImagenes.Location = new System.Drawing.Point(117, 11);
            this.lblCantidadImagenes.Name = "lblCantidadImagenes";
            this.lblCantidadImagenes.Size = new System.Drawing.Size(56, 26);
            this.lblCantidadImagenes.TabIndex = 6;
            this.lblCantidadImagenes.Text = "Imagenes:\r\n1\r\n";
            this.lblCantidadImagenes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBorrarImagenes
            // 
            this.btnBorrarImagenes.BackColor = System.Drawing.Color.Brown;
            this.btnBorrarImagenes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrarImagenes.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnBorrarImagenes.Location = new System.Drawing.Point(8, 9);
            this.btnBorrarImagenes.Name = "btnBorrarImagenes";
            this.btnBorrarImagenes.Size = new System.Drawing.Size(95, 28);
            this.btnBorrarImagenes.TabIndex = 5;
            this.btnBorrarImagenes.Text = "Borrar todo";
            this.btnBorrarImagenes.UseVisualStyleBackColor = false;
            this.btnBorrarImagenes.Click += new System.EventHandler(this.btnBorrarImagenes_Click);
            // 
            // btnAnterior
            // 
            this.btnAnterior.Location = new System.Drawing.Point(8, 197);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Size = new System.Drawing.Size(77, 28);
            this.btnAnterior.TabIndex = 4;
            this.btnAnterior.Text = "Anterior";
            this.btnAnterior.UseVisualStyleBackColor = true;
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            // 
            // btnSiguiente
            // 
            this.btnSiguiente.Location = new System.Drawing.Point(206, 197);
            this.btnSiguiente.Name = "btnSiguiente";
            this.btnSiguiente.Size = new System.Drawing.Size(77, 28);
            this.btnSiguiente.TabIndex = 3;
            this.btnSiguiente.Text = "Siguiente";
            this.btnSiguiente.UseVisualStyleBackColor = true;
            this.btnSiguiente.Click += new System.EventHandler(this.btnSiguiente_Click);
            // 
            // btnImagen
            // 
            this.btnImagen.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnImagen.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImagen.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnImagen.Location = new System.Drawing.Point(188, 9);
            this.btnImagen.Name = "btnImagen";
            this.btnImagen.Size = new System.Drawing.Size(95, 28);
            this.btnImagen.TabIndex = 2;
            this.btnImagen.Text = "Cargar";
            this.btnImagen.UseVisualStyleBackColor = false;
            this.btnImagen.Click += new System.EventHandler(this.btnImagen_Click);
            // 
            // pbImagen
            // 
            this.pbImagen.Location = new System.Drawing.Point(3, 3);
            this.pbImagen.Name = "pbImagen";
            this.pbImagen.Size = new System.Drawing.Size(284, 222);
            this.pbImagen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbImagen.TabIndex = 1;
            this.pbImagen.TabStop = false;
            // 
            // txtTitulo
            // 
            this.txtTitulo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTitulo.Location = new System.Drawing.Point(371, 41);
            this.txtTitulo.Multiline = true;
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(394, 42);
            this.txtTitulo.TabIndex = 2;
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescripcion.Location = new System.Drawing.Point(371, 114);
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(394, 96);
            this.txtDescripcion.TabIndex = 4;
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescripcion.Location = new System.Drawing.Point(378, 95);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(82, 16);
            this.lblDescripcion.TabIndex = 3;
            this.lblDescripcion.Text = "Descripcion:";
            // 
            // txtRutaArchivo
            // 
            this.txtRutaArchivo.Enabled = false;
            this.txtRutaArchivo.Location = new System.Drawing.Point(14, 280);
            this.txtRutaArchivo.Name = "txtRutaArchivo";
            this.txtRutaArchivo.Size = new System.Drawing.Size(250, 20);
            this.txtRutaArchivo.TabIndex = 6;
            // 
            // lblRutaArchivo
            // 
            this.lblRutaArchivo.AutoSize = true;
            this.lblRutaArchivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRutaArchivo.Location = new System.Drawing.Point(15, 260);
            this.lblRutaArchivo.Name = "lblRutaArchivo";
            this.lblRutaArchivo.Size = new System.Drawing.Size(85, 16);
            this.lblRutaArchivo.TabIndex = 5;
            this.lblRutaArchivo.Text = "Ruta archivo:";
            // 
            // chkEsDigital
            // 
            this.chkEsDigital.AutoSize = true;
            this.chkEsDigital.Location = new System.Drawing.Point(268, 259);
            this.chkEsDigital.Name = "chkEsDigital";
            this.chkEsDigital.Size = new System.Drawing.Size(68, 17);
            this.chkEsDigital.TabIndex = 7;
            this.chkEsDigital.Text = "Es digital";
            this.chkEsDigital.UseVisualStyleBackColor = true;
            this.chkEsDigital.CheckedChanged += new System.EventHandler(this.chkEsDigital_CheckedChanged);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardar.Location = new System.Drawing.Point(673, 619);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(92, 28);
            this.btnGuardar.TabIndex = 8;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(15, 306);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "Tags:";
            // 
            // chkListTags
            // 
            this.chkListTags.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.chkListTags.FormattingEnabled = true;
            this.chkListTags.Location = new System.Drawing.Point(14, 325);
            this.chkListTags.Name = "chkListTags";
            this.chkListTags.Size = new System.Drawing.Size(322, 244);
            this.chkListTags.TabIndex = 10;
            // 
            // lblDependencias
            // 
            this.lblDependencias.AutoSize = true;
            this.lblDependencias.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDependencias.Location = new System.Drawing.Point(378, 259);
            this.lblDependencias.Name = "lblDependencias";
            this.lblDependencias.Size = new System.Drawing.Size(99, 16);
            this.lblDependencias.TabIndex = 11;
            this.lblDependencias.Text = "Dependencias:";
            // 
            // dgvDependencias
            // 
            this.dgvDependencias.AllowUserToAddRows = false;
            this.dgvDependencias.AllowUserToDeleteRows = false;
            this.dgvDependencias.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDependencias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDependencias.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Seleccionado,
            this.Nombre,
            this.UnidadDependencia,
            this.Cantidad});
            this.dgvDependencias.Location = new System.Drawing.Point(371, 280);
            this.dgvDependencias.Name = "dgvDependencias";
            this.dgvDependencias.Size = new System.Drawing.Size(391, 138);
            this.dgvDependencias.TabIndex = 12;
            this.dgvDependencias.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDependencias_CellValueChanged);
            this.dgvDependencias.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvDependencias_CurrentCellDirtyStateChanged);
            this.dgvDependencias.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvDependencias_DataError);
            this.dgvDependencias.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvDependencias_EditingControlShowing);
            // 
            // Seleccionado
            // 
            this.Seleccionado.HeaderText = "";
            this.Seleccionado.Name = "Seleccionado";
            this.Seleccionado.Width = 30;
            // 
            // Nombre
            // 
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            this.Nombre.Width = 170;
            // 
            // UnidadDependencia
            // 
            this.UnidadDependencia.HeaderText = "Unidad";
            this.UnidadDependencia.Name = "UnidadDependencia";
            this.UnidadDependencia.Width = 80;
            // 
            // Cantidad
            // 
            this.Cantidad.HeaderText = "Cantidad";
            this.Cantidad.Name = "Cantidad";
            this.Cantidad.Width = 70;
            // 
            // btnRuta
            // 
            this.btnRuta.Enabled = false;
            this.btnRuta.Location = new System.Drawing.Point(280, 278);
            this.btnRuta.Name = "btnRuta";
            this.btnRuta.Size = new System.Drawing.Size(56, 23);
            this.btnRuta.TabIndex = 13;
            this.btnRuta.Text = "Cargar";
            this.btnRuta.UseVisualStyleBackColor = true;
            this.btnRuta.Click += new System.EventHandler(this.btnRuta_Click);
            // 
            // txtPrecio
            // 
            this.txtPrecio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPrecio.Location = new System.Drawing.Point(423, 605);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(100, 20);
            this.txtPrecio.TabIndex = 15;
            this.txtPrecio.Text = "0";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(368, 606);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 16);
            this.label2.TabIndex = 14;
            this.label2.Text = "Precio:";
            // 
            // lblGasto
            // 
            this.lblGasto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblGasto.AutoSize = true;
            this.lblGasto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGasto.Location = new System.Drawing.Point(15, 609);
            this.lblGasto.Name = "lblGasto";
            this.lblGasto.Size = new System.Drawing.Size(63, 16);
            this.lblGasto.TabIndex = 16;
            this.lblGasto.Text = "Gasto: 0$";
            // 
            // lblPrecioRecomendado
            // 
            this.lblPrecioRecomendado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblPrecioRecomendado.AutoSize = true;
            this.lblPrecioRecomendado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioRecomendado.Location = new System.Drawing.Point(16, 631);
            this.lblPrecioRecomendado.Name = "lblPrecioRecomendado";
            this.lblPrecioRecomendado.Size = new System.Drawing.Size(157, 16);
            this.lblPrecioRecomendado.TabIndex = 17;
            this.lblPrecioRecomendado.Text = "PrecioRecomendado: 0$";
            // 
            // txtMultiplicador
            // 
            this.txtMultiplicador.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMultiplicador.Location = new System.Drawing.Point(453, 627);
            this.txtMultiplicador.Name = "txtMultiplicador";
            this.txtMultiplicador.Size = new System.Drawing.Size(70, 20);
            this.txtMultiplicador.TabIndex = 19;
            this.txtMultiplicador.Text = "0";
            this.txtMultiplicador.TextChanged += new System.EventHandler(this.txtMultiplicador_TextChanged);
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(368, 628);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 16);
            this.label3.TabIndex = 18;
            this.label3.Text = "Multiplicador:";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCodigo.Location = new System.Drawing.Point(478, 221);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(240, 20);
            this.txtCodigo.TabIndex = 23;
            this.txtCodigo.Text = "0";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(375, 222);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 16);
            this.label5.TabIndex = 22;
            this.label5.Text = "Codigo interno:";
            // 
            // chkEsDirectorio
            // 
            this.chkEsDirectorio.AutoSize = true;
            this.chkEsDirectorio.Location = new System.Drawing.Point(176, 258);
            this.chkEsDirectorio.Name = "chkEsDirectorio";
            this.chkEsDirectorio.Size = new System.Drawing.Size(86, 17);
            this.chkEsDirectorio.TabIndex = 24;
            this.chkEsDirectorio.Text = "Es Directorio";
            this.chkEsDirectorio.UseVisualStyleBackColor = true;
            this.chkEsDirectorio.CheckedChanged += new System.EventHandler(this.chkEsDirectorio_CheckedChanged);
            // 
            // dgvVariantes
            // 
            this.dgvVariantes.AllowUserToAddRows = false;
            this.dgvVariantes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvVariantes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVariantes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clNombre,
            this.clPrecio,
            this.clVer,
            this.clBorrar,
            this.clDuplicar});
            this.dgvVariantes.Location = new System.Drawing.Point(371, 459);
            this.dgvVariantes.Name = "dgvVariantes";
            this.dgvVariantes.Size = new System.Drawing.Size(391, 126);
            this.dgvVariantes.TabIndex = 26;
            this.dgvVariantes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVariantes_CellContentClick);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(378, 436);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 16);
            this.label4.TabIndex = 25;
            this.label4.Text = "Variantes:";
            // 
            // btnAgregarVariante
            // 
            this.btnAgregarVariante.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregarVariante.Location = new System.Drawing.Point(648, 424);
            this.btnAgregarVariante.Name = "btnAgregarVariante";
            this.btnAgregarVariante.Size = new System.Drawing.Size(114, 31);
            this.btnAgregarVariante.TabIndex = 27;
            this.btnAgregarVariante.Text = "Agregar variante";
            this.btnAgregarVariante.UseVisualStyleBackColor = true;
            this.btnAgregarVariante.Click += new System.EventHandler(this.btnAgregarVariante_Click);
            // 
            // lblAviso
            // 
            this.lblAviso.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblAviso.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAviso.Location = new System.Drawing.Point(15, 574);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.Size = new System.Drawing.Size(321, 35);
            this.lblAviso.TabIndex = 28;
            this.lblAviso.Text = "Aviso: ";
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Location = new System.Drawing.Point(564, 619);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(103, 28);
            this.button1.TabIndex = 29;
            this.button1.Text = "Actualizar precios";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // clNombre
            // 
            this.clNombre.HeaderText = "Nombre";
            this.clNombre.Name = "clNombre";
            this.clNombre.ReadOnly = true;
            this.clNombre.Width = 150;
            // 
            // clPrecio
            // 
            this.clPrecio.HeaderText = "Precio";
            this.clPrecio.Name = "clPrecio";
            this.clPrecio.ReadOnly = true;
            this.clPrecio.Width = 80;
            // 
            // clVer
            // 
            this.clVer.HeaderText = "Ver";
            this.clVer.Name = "clVer";
            this.clVer.ReadOnly = true;
            // 
            // clBorrar
            // 
            this.clBorrar.HeaderText = "Eliminar";
            this.clBorrar.Name = "clBorrar";
            // 
            // clDuplicar
            // 
            this.clDuplicar.HeaderText = "Duplicar";
            this.clDuplicar.Name = "clDuplicar";
            // 
            // ProductosABM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(774, 658);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblAviso);
            this.Controls.Add(this.btnAgregarVariante);
            this.Controls.Add(this.dgvVariantes);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.chkEsDirectorio);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtMultiplicador);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblPrecioRecomendado);
            this.Controls.Add(this.lblGasto);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnRuta);
            this.Controls.Add(this.dgvDependencias);
            this.Controls.Add(this.lblDependencias);
            this.Controls.Add(this.chkListTags);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.chkEsDigital);
            this.Controls.Add(this.txtRutaArchivo);
            this.Controls.Add(this.lblRutaArchivo);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblTitulo);
            this.Name = "ProductosABM";
            this.Text = "Productos";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImagen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDependencias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVariantes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pbImagen;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Button btnImagen;
        private System.Windows.Forms.TextBox txtRutaArchivo;
        private System.Windows.Forms.Label lblRutaArchivo;
        private System.Windows.Forms.CheckBox chkEsDigital;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckedListBox chkListTags;
        private System.Windows.Forms.Label lblDependencias;
        private System.Windows.Forms.DataGridView dgvDependencias;
        private System.Windows.Forms.Button btnRuta;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblGasto;
        private System.Windows.Forms.Label lblPrecioRecomendado;
        private System.Windows.Forms.TextBox txtMultiplicador;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Button btnSiguiente;
        private System.Windows.Forms.Button btnBorrarImagenes;
        private System.Windows.Forms.CheckBox chkEsDirectorio;
        private System.Windows.Forms.Label lblCantidadImagenes;
        private System.Windows.Forms.DataGridView dgvVariantes;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnAgregarVariante;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Seleccionado;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewComboBoxColumn UnidadDependencia;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.Label lblAviso;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn clNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn clPrecio;
        private System.Windows.Forms.DataGridViewButtonColumn clVer;
        private System.Windows.Forms.DataGridViewButtonColumn clBorrar;
        private System.Windows.Forms.DataGridViewButtonColumn clDuplicar;
    }
}