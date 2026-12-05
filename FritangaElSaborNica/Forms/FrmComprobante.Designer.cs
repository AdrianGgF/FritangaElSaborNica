namespace FritangaElSaborNica.Forms
{
    partial class FrmComprobante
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlEncabezadoComprobante = new System.Windows.Forms.Panel();
            this.lblNombreNegocio = new System.Windows.Forms.Label();
            this.pnlDatosCliente = new System.Windows.Forms.Panel();
            this.lblTituloComprobante = new System.Windows.Forms.Label();
            this.lblEtiquetaNumero = new System.Windows.Forms.Label();
            this.lblEtiquetaCliente = new System.Windows.Forms.Label();
            this.lblEtiquetaFecha = new System.Windows.Forms.Label();
            this.lblEtiquetaHora = new System.Windows.Forms.Label();
            this.lblNumeroComprobante = new System.Windows.Forms.Label();
            this.lblNombreCliente = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblHora = new System.Windows.Forms.Label();
            this.gbTituloDetalle = new System.Windows.Forms.GroupBox();
            this.dgvDetalleComprobante = new System.Windows.Forms.DataGridView();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTotales = new System.Windows.Forms.Panel();
            this.lblEtiquetaSubtotal = new System.Windows.Forms.Label();
            this.lblEtiquetaIVA = new System.Windows.Forms.Label();
            this.lblEtiquetaTotal = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblIVA = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.picGracias = new System.Windows.Forms.PictureBox();
            this.picImagenComida = new System.Windows.Forms.PictureBox();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.picDecoracion = new System.Windows.Forms.PictureBox();
            this.pnlEncabezadoComprobante.SuspendLayout();
            this.pnlDatosCliente.SuspendLayout();
            this.gbTituloDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleComprobante)).BeginInit();
            this.pnlTotales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGracias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImagenComida)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDecoracion)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlEncabezadoComprobante
            // 
            this.pnlEncabezadoComprobante.Controls.Add(this.lblTituloComprobante);
            this.pnlEncabezadoComprobante.Controls.Add(this.lblNombreNegocio);
            this.pnlEncabezadoComprobante.Controls.Add(this.picImagenComida);
            this.pnlEncabezadoComprobante.Controls.Add(this.picLogo);
            this.pnlEncabezadoComprobante.Location = new System.Drawing.Point(0, 2);
            this.pnlEncabezadoComprobante.Name = "pnlEncabezadoComprobante";
            this.pnlEncabezadoComprobante.Size = new System.Drawing.Size(453, 100);
            this.pnlEncabezadoComprobante.TabIndex = 0;
            // 
            // lblNombreNegocio
            // 
            this.lblNombreNegocio.AutoSize = true;
            this.lblNombreNegocio.BackColor = System.Drawing.Color.Transparent;
            this.lblNombreNegocio.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreNegocio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblNombreNegocio.Location = new System.Drawing.Point(105, 21);
            this.lblNombreNegocio.Name = "lblNombreNegocio";
            this.lblNombreNegocio.Size = new System.Drawing.Size(248, 25);
            this.lblNombreNegocio.TabIndex = 1;
            this.lblNombreNegocio.Text = "FRITANGA EL SABOR NICA";
            this.lblNombreNegocio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDatosCliente
            // 
            this.pnlDatosCliente.Controls.Add(this.lblHora);
            this.pnlDatosCliente.Controls.Add(this.lblFecha);
            this.pnlDatosCliente.Controls.Add(this.lblNombreCliente);
            this.pnlDatosCliente.Controls.Add(this.picDecoracion);
            this.pnlDatosCliente.Controls.Add(this.lblNumeroComprobante);
            this.pnlDatosCliente.Controls.Add(this.lblEtiquetaHora);
            this.pnlDatosCliente.Controls.Add(this.lblEtiquetaFecha);
            this.pnlDatosCliente.Controls.Add(this.lblEtiquetaCliente);
            this.pnlDatosCliente.Controls.Add(this.lblEtiquetaNumero);
            this.pnlDatosCliente.Location = new System.Drawing.Point(0, 102);
            this.pnlDatosCliente.Name = "pnlDatosCliente";
            this.pnlDatosCliente.Size = new System.Drawing.Size(453, 122);
            this.pnlDatosCliente.TabIndex = 1;
            // 
            // lblTituloComprobante
            // 
            this.lblTituloComprobante.AutoSize = true;
            this.lblTituloComprobante.BackColor = System.Drawing.Color.Transparent;
            this.lblTituloComprobante.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloComprobante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblTituloComprobante.Location = new System.Drawing.Point(145, 60);
            this.lblTituloComprobante.Name = "lblTituloComprobante";
            this.lblTituloComprobante.Size = new System.Drawing.Size(154, 15);
            this.lblTituloComprobante.TabIndex = 2;
            this.lblTituloComprobante.Text = "COMPROBANTE DE VENTA";
            this.lblTituloComprobante.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEtiquetaNumero
            // 
            this.lblEtiquetaNumero.AutoSize = true;
            this.lblEtiquetaNumero.BackColor = System.Drawing.Color.Transparent;
            this.lblEtiquetaNumero.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEtiquetaNumero.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblEtiquetaNumero.Location = new System.Drawing.Point(10, 16);
            this.lblEtiquetaNumero.Name = "lblEtiquetaNumero";
            this.lblEtiquetaNumero.Size = new System.Drawing.Size(106, 15);
            this.lblEtiquetaNumero.TabIndex = 1;
            this.lblEtiquetaNumero.Text = "Comprobante N.º:";
            // 
            // lblEtiquetaCliente
            // 
            this.lblEtiquetaCliente.AutoSize = true;
            this.lblEtiquetaCliente.BackColor = System.Drawing.Color.Transparent;
            this.lblEtiquetaCliente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEtiquetaCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblEtiquetaCliente.Location = new System.Drawing.Point(28, 39);
            this.lblEtiquetaCliente.Name = "lblEtiquetaCliente";
            this.lblEtiquetaCliente.Size = new System.Drawing.Size(49, 15);
            this.lblEtiquetaCliente.TabIndex = 2;
            this.lblEtiquetaCliente.Text = "Cliente:";
            // 
            // lblEtiquetaFecha
            // 
            this.lblEtiquetaFecha.AutoSize = true;
            this.lblEtiquetaFecha.BackColor = System.Drawing.Color.Transparent;
            this.lblEtiquetaFecha.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEtiquetaFecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblEtiquetaFecha.Location = new System.Drawing.Point(28, 67);
            this.lblEtiquetaFecha.Name = "lblEtiquetaFecha";
            this.lblEtiquetaFecha.Size = new System.Drawing.Size(42, 15);
            this.lblEtiquetaFecha.TabIndex = 3;
            this.lblEtiquetaFecha.Text = "Fecha:";
            // 
            // lblEtiquetaHora
            // 
            this.lblEtiquetaHora.AutoSize = true;
            this.lblEtiquetaHora.BackColor = System.Drawing.Color.Transparent;
            this.lblEtiquetaHora.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEtiquetaHora.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblEtiquetaHora.Location = new System.Drawing.Point(28, 97);
            this.lblEtiquetaHora.Name = "lblEtiquetaHora";
            this.lblEtiquetaHora.Size = new System.Drawing.Size(37, 15);
            this.lblEtiquetaHora.TabIndex = 4;
            this.lblEtiquetaHora.Text = "Hora:";
            // 
            // lblNumeroComprobante
            // 
            this.lblNumeroComprobante.AutoSize = true;
            this.lblNumeroComprobante.BackColor = System.Drawing.Color.Transparent;
            this.lblNumeroComprobante.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroComprobante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblNumeroComprobante.Location = new System.Drawing.Point(123, 17);
            this.lblNumeroComprobante.Name = "lblNumeroComprobante";
            this.lblNumeroComprobante.Size = new System.Drawing.Size(43, 15);
            this.lblNumeroComprobante.TabIndex = 5;
            this.lblNumeroComprobante.Text = "000001";
            this.lblNumeroComprobante.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNombreCliente
            // 
            this.lblNombreCliente.AutoSize = true;
            this.lblNombreCliente.BackColor = System.Drawing.Color.Transparent;
            this.lblNombreCliente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblNombreCliente.Location = new System.Drawing.Point(123, 41);
            this.lblNombreCliente.Name = "lblNombreCliente";
            this.lblNombreCliente.Size = new System.Drawing.Size(108, 15);
            this.lblNombreCliente.TabIndex = 6;
            this.lblNombreCliente.Text = "Nombre del cliente";
            this.lblNombreCliente.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.BackColor = System.Drawing.Color.Transparent;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblFecha.Location = new System.Drawing.Point(123, 69);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(65, 15);
            this.lblFecha.TabIndex = 7;
            this.lblFecha.Text = "04/12/2026";
            this.lblFecha.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHora
            // 
            this.lblHora.AutoSize = true;
            this.lblHora.BackColor = System.Drawing.Color.Transparent;
            this.lblHora.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblHora.Location = new System.Drawing.Point(123, 99);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(56, 15);
            this.lblHora.TabIndex = 8;
            this.lblHora.Text = "10:30 AM";
            this.lblHora.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbTituloDetalle
            // 
            this.gbTituloDetalle.Controls.Add(this.dgvDetalleComprobante);
            this.gbTituloDetalle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbTituloDetalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.gbTituloDetalle.Location = new System.Drawing.Point(0, 230);
            this.gbTituloDetalle.Name = "gbTituloDetalle";
            this.gbTituloDetalle.Size = new System.Drawing.Size(453, 176);
            this.gbTituloDetalle.TabIndex = 2;
            this.gbTituloDetalle.TabStop = false;
            this.gbTituloDetalle.Text = "DETALLE DE LA COMPRA";
            // 
            // dgvDetalleComprobante
            // 
            this.dgvDetalleComprobante.AllowUserToAddRows = false;
            this.dgvDetalleComprobante.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(230)))));
            this.dgvDetalleComprobante.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDetalleComprobante.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalleComprobante.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvDetalleComprobante.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetalleComprobante.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDetalleComprobante.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDetalleComprobante.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDetalleComprobante.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDetalleComprobante.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalleComprobante.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNumero,
            this.colProducto,
            this.colCantidad,
            this.colPrecio,
            this.colSubtotal});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(220)))), ((int)(((byte)(203)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDetalleComprobante.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDetalleComprobante.EnableHeadersVisualStyles = false;
            this.dgvDetalleComprobante.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(220)))), ((int)(((byte)(203)))));
            this.dgvDetalleComprobante.Location = new System.Drawing.Point(5, 18);
            this.dgvDetalleComprobante.Margin = new System.Windows.Forms.Padding(2);
            this.dgvDetalleComprobante.MultiSelect = false;
            this.dgvDetalleComprobante.Name = "dgvDetalleComprobante";
            this.dgvDetalleComprobante.ReadOnly = true;
            this.dgvDetalleComprobante.RowHeadersVisible = false;
            this.dgvDetalleComprobante.RowHeadersWidth = 62;
            this.dgvDetalleComprobante.RowTemplate.Height = 28;
            this.dgvDetalleComprobante.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dgvDetalleComprobante.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalleComprobante.Size = new System.Drawing.Size(437, 148);
            this.dgvDetalleComprobante.TabIndex = 1;
            // 
            // colNumero
            // 
            this.colNumero.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colNumero.FillWeight = 65F;
            this.colNumero.HeaderText = "Número";
            this.colNumero.MinimumWidth = 8;
            this.colNumero.Name = "colNumero";
            this.colNumero.ReadOnly = true;
            // 
            // colProducto
            // 
            this.colProducto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colProducto.FillWeight = 80F;
            this.colProducto.HeaderText = "Producto";
            this.colProducto.MinimumWidth = 8;
            this.colProducto.Name = "colProducto";
            this.colProducto.ReadOnly = true;
            // 
            // colCantidad
            // 
            this.colCantidad.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colCantidad.FillWeight = 65F;
            this.colCantidad.HeaderText = "Cantidad";
            this.colCantidad.MinimumWidth = 8;
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.ReadOnly = true;
            // 
            // colPrecio
            // 
            this.colPrecio.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPrecio.FillWeight = 65F;
            this.colPrecio.HeaderText = "Precio unitario";
            this.colPrecio.MinimumWidth = 8;
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.ReadOnly = true;
            // 
            // colSubtotal
            // 
            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            // 
            // pnlTotales
            // 
            this.pnlTotales.Controls.Add(this.btnCerrar);
            this.pnlTotales.Controls.Add(this.picGracias);
            this.pnlTotales.Controls.Add(this.lblTotal);
            this.pnlTotales.Controls.Add(this.lblIVA);
            this.pnlTotales.Controls.Add(this.lblSubtotal);
            this.pnlTotales.Controls.Add(this.lblEtiquetaTotal);
            this.pnlTotales.Controls.Add(this.lblEtiquetaIVA);
            this.pnlTotales.Controls.Add(this.lblEtiquetaSubtotal);
            this.pnlTotales.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlTotales.Location = new System.Drawing.Point(0, 412);
            this.pnlTotales.Name = "pnlTotales";
            this.pnlTotales.Size = new System.Drawing.Size(442, 117);
            this.pnlTotales.TabIndex = 3;
            // 
            // lblEtiquetaSubtotal
            // 
            this.lblEtiquetaSubtotal.AutoSize = true;
            this.lblEtiquetaSubtotal.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEtiquetaSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblEtiquetaSubtotal.Location = new System.Drawing.Point(22, 11);
            this.lblEtiquetaSubtotal.Name = "lblEtiquetaSubtotal";
            this.lblEtiquetaSubtotal.Size = new System.Drawing.Size(72, 20);
            this.lblEtiquetaSubtotal.TabIndex = 0;
            this.lblEtiquetaSubtotal.Text = "Subtotal:";
            // 
            // lblEtiquetaIVA
            // 
            this.lblEtiquetaIVA.AutoSize = true;
            this.lblEtiquetaIVA.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEtiquetaIVA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblEtiquetaIVA.Location = new System.Drawing.Point(22, 43);
            this.lblEtiquetaIVA.Name = "lblEtiquetaIVA";
            this.lblEtiquetaIVA.Size = new System.Drawing.Size(85, 20);
            this.lblEtiquetaIVA.TabIndex = 1;
            this.lblEtiquetaIVA.Text = "IVA (15%):";
            // 
            // lblEtiquetaTotal
            // 
            this.lblEtiquetaTotal.AutoSize = true;
            this.lblEtiquetaTotal.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEtiquetaTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblEtiquetaTotal.Location = new System.Drawing.Point(22, 79);
            this.lblEtiquetaTotal.Name = "lblEtiquetaTotal";
            this.lblEtiquetaTotal.Size = new System.Drawing.Size(58, 20);
            this.lblEtiquetaTotal.TabIndex = 2;
            this.lblEtiquetaTotal.Text = "TOTAL:";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtotal.Location = new System.Drawing.Point(100, 15);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(45, 15);
            this.lblSubtotal.TabIndex = 3;
            this.lblSubtotal.Text = "C$ 0.00";
            // 
            // lblIVA
            // 
            this.lblIVA.AutoSize = true;
            this.lblIVA.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIVA.Location = new System.Drawing.Point(100, 47);
            this.lblIVA.Name = "lblIVA";
            this.lblIVA.Size = new System.Drawing.Size(45, 15);
            this.lblIVA.TabIndex = 4;
            this.lblIVA.Text = "C$ 0.00";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(100, 83);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(45, 15);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "C$ 0.00";
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Location = new System.Drawing.Point(364, 89);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 23);
            this.btnCerrar.TabIndex = 7;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // picGracias
            // 
            this.picGracias.BackColor = System.Drawing.Color.Transparent;
            this.picGracias.Image = global::FritangaElSaborNica.Properties.Resources.picGracias;
            this.picGracias.Location = new System.Drawing.Point(185, 3);
            this.picGracias.Name = "picGracias";
            this.picGracias.Size = new System.Drawing.Size(254, 109);
            this.picGracias.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGracias.TabIndex = 6;
            this.picGracias.TabStop = false;
            // 
            // picImagenComida
            // 
            this.picImagenComida.BackColor = System.Drawing.Color.Transparent;
            this.picImagenComida.Image = global::FritangaElSaborNica.Properties.Resources.picImagenComida;
            this.picImagenComida.Location = new System.Drawing.Point(319, 0);
            this.picImagenComida.Name = "picImagenComida";
            this.picImagenComida.Size = new System.Drawing.Size(134, 100);
            this.picImagenComida.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picImagenComida.TabIndex = 3;
            this.picImagenComida.TabStop = false;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = global::FritangaElSaborNica.Properties.Resources.logo_comprobante;
            this.picLogo.Location = new System.Drawing.Point(0, 0);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(125, 100);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // picDecoracion
            // 
            this.picDecoracion.BackColor = System.Drawing.Color.Transparent;
            this.picDecoracion.Image = global::FritangaElSaborNica.Properties.Resources.picDecoracion;
            this.picDecoracion.Location = new System.Drawing.Point(239, 6);
            this.picDecoracion.Name = "picDecoracion";
            this.picDecoracion.Size = new System.Drawing.Size(214, 112);
            this.picDecoracion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDecoracion.TabIndex = 0;
            this.picDecoracion.TabStop = false;
            // 
            // FrmComprobante
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(454, 536);
            this.Controls.Add(this.pnlTotales);
            this.Controls.Add(this.gbTituloDetalle);
            this.Controls.Add(this.pnlEncabezadoComprobante);
            this.Controls.Add(this.pnlDatosCliente);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmComprobante";
            this.Text = "Comprobante";
            this.pnlEncabezadoComprobante.ResumeLayout(false);
            this.pnlEncabezadoComprobante.PerformLayout();
            this.pnlDatosCliente.ResumeLayout(false);
            this.pnlDatosCliente.PerformLayout();
            this.gbTituloDetalle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleComprobante)).EndInit();
            this.pnlTotales.ResumeLayout(false);
            this.pnlTotales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picGracias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picImagenComida)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDecoracion)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezadoComprobante;
        private System.Windows.Forms.Label lblNombreNegocio;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Panel pnlDatosCliente;
        private System.Windows.Forms.PictureBox picImagenComida;
        private System.Windows.Forms.Label lblTituloComprobante;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblNombreCliente;
        private System.Windows.Forms.Label lblNumeroComprobante;
        private System.Windows.Forms.Label lblEtiquetaHora;
        private System.Windows.Forms.Label lblEtiquetaFecha;
        private System.Windows.Forms.Label lblEtiquetaCliente;
        private System.Windows.Forms.Label lblEtiquetaNumero;
        private System.Windows.Forms.PictureBox picDecoracion;
        private System.Windows.Forms.GroupBox gbTituloDetalle;
        private System.Windows.Forms.DataGridView dgvDetalleComprobante;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.Panel pnlTotales;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblIVA;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblEtiquetaTotal;
        private System.Windows.Forms.Label lblEtiquetaIVA;
        private System.Windows.Forms.Label lblEtiquetaSubtotal;
        private System.Windows.Forms.PictureBox picGracias;
        private System.Windows.Forms.Button btnCerrar;
    }
}