namespace FritangaElSaborNica.Forms
{
    partial class FrmPrincipal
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblHora = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.picBanner = new System.Windows.Forms.PictureBox();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.picFechaHora = new System.Windows.Forms.PictureBox();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.picPostres = new System.Windows.Forms.PictureBox();
            this.picBebidas = new System.Windows.Forms.PictureBox();
            this.picTradicionales = new System.Windows.Forms.PictureBox();
            this.picFrituras = new System.Windows.Forms.PictureBox();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlFactura = new System.Windows.Forms.Panel();
            this.lblTotalTitulo = new System.Windows.Forms.Label();
            this.lblIVATitulo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnFinalizar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.lblIVA = new System.Windows.Forms.Label();
            this.lblFactura = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.dgvPedido = new System.Windows.Forms.DataGridView();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timerFechaHora = new System.Windows.Forms.Timer(this.components);
            this.picPlatosFuertes = new System.Windows.Forms.PictureBox();
            this.pnlEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFechaHora)).BeginInit();
            this.pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPostres)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBebidas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTradicionales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrituras)).BeginInit();
            this.pnlFactura.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedido)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPlatosFuertes)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlEncabezado.Controls.Add(this.lblHora);
            this.pnlEncabezado.Controls.Add(this.lblFecha);
            this.pnlEncabezado.Controls.Add(this.picBanner);
            this.pnlEncabezado.Controls.Add(this.picLogo);
            this.pnlEncabezado.Controls.Add(this.picFechaHora);
            this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
            this.pnlEncabezado.Margin = new System.Windows.Forms.Padding(2);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(1271, 190);
            this.pnlEncabezado.TabIndex = 0;
            this.pnlEncabezado.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlEncabezado_Paint);
            // 
            // lblHora
            // 
            this.lblHora.BackColor = System.Drawing.Color.Transparent;
            this.lblHora.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblHora.Location = new System.Drawing.Point(1133, 112);
            this.lblHora.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(140, 35);
            this.lblHora.TabIndex = 3;
            this.lblHora.Text = "02:30:00 PM";
            this.lblHora.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFecha
            // 
            this.lblFecha.BackColor = System.Drawing.Color.Transparent;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblFecha.Location = new System.Drawing.Point(1133, 45);
            this.lblFecha.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(140, 35);
            this.lblFecha.TabIndex = 2;
            this.lblFecha.Text = "02/12/2026";
            this.lblFecha.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picBanner
            // 
            this.picBanner.Image = global::FritangaElSaborNica.Properties.Resources.banner_nicaragua;
            this.picBanner.Location = new System.Drawing.Point(259, 0);
            this.picBanner.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.picBanner.Name = "picBanner";
            this.picBanner.Size = new System.Drawing.Size(626, 191);
            this.picBanner.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBanner.TabIndex = 5;
            this.picBanner.TabStop = false;
            // 
            // picLogo
            // 
            this.picLogo.Image = global::FritangaElSaborNica.Properties.Resources.logo_fritanga;
            this.picLogo.Location = new System.Drawing.Point(0, 0);
            this.picLogo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(255, 190);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogo.TabIndex = 4;
            this.picLogo.TabStop = false;
            this.picLogo.Click += new System.EventHandler(this.picLogo_Click);
            // 
            // picFechaHora
            // 
            this.picFechaHora.Image = global::FritangaElSaborNica.Properties.Resources.banner_fecha_hora;
            this.picFechaHora.Location = new System.Drawing.Point(889, 0);
            this.picFechaHora.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.picFechaHora.Name = "picFechaHora";
            this.picFechaHora.Size = new System.Drawing.Size(384, 191);
            this.picFechaHora.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picFechaHora.TabIndex = 6;
            this.picFechaHora.TabStop = false;
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.pnlMenu.Controls.Add(this.picPostres);
            this.pnlMenu.Controls.Add(this.picBebidas);
            this.pnlMenu.Controls.Add(this.picTradicionales);
            this.pnlMenu.Controls.Add(this.picFrituras);
            this.pnlMenu.Controls.Add(this.picPlatosFuertes);
            this.pnlMenu.Location = new System.Drawing.Point(0, 196);
            this.pnlMenu.Margin = new System.Windows.Forms.Padding(2);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(255, 409);
            this.pnlMenu.TabIndex = 1;
            // 
            // picPostres
            // 
            this.picPostres.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picPostres.Image = global::FritangaElSaborNica.Properties.Resources.picPostres;
            this.picPostres.Location = new System.Drawing.Point(-17, 314);
            this.picPostres.Margin = new System.Windows.Forms.Padding(2);
            this.picPostres.Name = "picPostres";
            this.picPostres.Size = new System.Drawing.Size(272, 61);
            this.picPostres.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPostres.TabIndex = 4;
            this.picPostres.TabStop = false;
            this.picPostres.Click += new System.EventHandler(this.picPostres_Click);
            // 
            // picBebidas
            // 
            this.picBebidas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picBebidas.Image = global::FritangaElSaborNica.Properties.Resources.picBebidas;
            this.picBebidas.Location = new System.Drawing.Point(-17, 238);
            this.picBebidas.Margin = new System.Windows.Forms.Padding(2);
            this.picBebidas.Name = "picBebidas";
            this.picBebidas.Size = new System.Drawing.Size(272, 61);
            this.picBebidas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBebidas.TabIndex = 3;
            this.picBebidas.TabStop = false;
            this.picBebidas.Click += new System.EventHandler(this.picBebidas_Click);
            // 
            // picTradicionales
            // 
            this.picTradicionales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picTradicionales.Image = global::FritangaElSaborNica.Properties.Resources.picTradicionales;
            this.picTradicionales.Location = new System.Drawing.Point(-17, 161);
            this.picTradicionales.Margin = new System.Windows.Forms.Padding(2);
            this.picTradicionales.Name = "picTradicionales";
            this.picTradicionales.Size = new System.Drawing.Size(272, 61);
            this.picTradicionales.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picTradicionales.TabIndex = 2;
            this.picTradicionales.TabStop = false;
            this.picTradicionales.Click += new System.EventHandler(this.picTradicionales_Click);
            // 
            // picFrituras
            // 
            this.picFrituras.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picFrituras.Image = global::FritangaElSaborNica.Properties.Resources.picFrituras;
            this.picFrituras.Location = new System.Drawing.Point(-17, 87);
            this.picFrituras.Margin = new System.Windows.Forms.Padding(2);
            this.picFrituras.Name = "picFrituras";
            this.picFrituras.Size = new System.Drawing.Size(272, 61);
            this.picFrituras.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFrituras.TabIndex = 1;
            this.picFrituras.TabStop = false;
            this.picFrituras.Click += new System.EventHandler(this.picFrituras_Click);
            // 
            // pnlContenido
            // 
            this.pnlContenido.BackColor = System.Drawing.Color.White;
            this.pnlContenido.Location = new System.Drawing.Point(259, 196);
            this.pnlContenido.Margin = new System.Windows.Forms.Padding(2);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Size = new System.Drawing.Size(626, 409);
            this.pnlContenido.TabIndex = 2;
            this.pnlContenido.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlContenido_Paint);
            // 
            // pnlFactura
            // 
            this.pnlFactura.BackColor = System.Drawing.Color.Wheat;
            this.pnlFactura.Controls.Add(this.lblTotalTitulo);
            this.pnlFactura.Controls.Add(this.lblIVATitulo);
            this.pnlFactura.Controls.Add(this.label1);
            this.pnlFactura.Controls.Add(this.btnFinalizar);
            this.pnlFactura.Controls.Add(this.btnLimpiar);
            this.pnlFactura.Controls.Add(this.btnEliminar);
            this.pnlFactura.Controls.Add(this.lblIVA);
            this.pnlFactura.Controls.Add(this.lblFactura);
            this.pnlFactura.Controls.Add(this.lblSubtotal);
            this.pnlFactura.Controls.Add(this.lblTotal);
            this.pnlFactura.Controls.Add(this.dgvPedido);
            this.pnlFactura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.pnlFactura.Location = new System.Drawing.Point(889, 196);
            this.pnlFactura.Margin = new System.Windows.Forms.Padding(2);
            this.pnlFactura.Name = "pnlFactura";
            this.pnlFactura.Size = new System.Drawing.Size(384, 409);
            this.pnlFactura.TabIndex = 3;
            // 
            // lblTotalTitulo
            // 
            this.lblTotalTitulo.AutoSize = true;
            this.lblTotalTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblTotalTitulo.Location = new System.Drawing.Point(69, 335);
            this.lblTotalTitulo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalTitulo.Name = "lblTotalTitulo";
            this.lblTotalTitulo.Size = new System.Drawing.Size(33, 15);
            this.lblTotalTitulo.TabIndex = 10;
            this.lblTotalTitulo.Text = "Total";
            // 
            // lblIVATitulo
            // 
            this.lblIVATitulo.AutoSize = true;
            this.lblIVATitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblIVATitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIVATitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblIVATitulo.Location = new System.Drawing.Point(69, 307);
            this.lblIVATitulo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblIVATitulo.Name = "lblIVATitulo";
            this.lblIVATitulo.Size = new System.Drawing.Size(24, 15);
            this.lblIVATitulo.TabIndex = 9;
            this.lblIVATitulo.Text = "IVA";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.label1.Location = new System.Drawing.Point(58, 277);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 15);
            this.label1.TabIndex = 8;
            this.label1.Text = "SubtotalTitulo";
            // 
            // btnFinalizar
            // 
            this.btnFinalizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.btnFinalizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFinalizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFinalizar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFinalizar.ForeColor = System.Drawing.Color.White;
            this.btnFinalizar.Location = new System.Drawing.Point(271, 365);
            this.btnFinalizar.Margin = new System.Windows.Forms.Padding(2);
            this.btnFinalizar.Name = "btnFinalizar";
            this.btnFinalizar.Size = new System.Drawing.Size(102, 31);
            this.btnFinalizar.TabIndex = 7;
            this.btnFinalizar.Text = "Finalizar Venta";
            this.btnFinalizar.UseVisualStyleBackColor = false;
            this.btnFinalizar.Click += new System.EventHandler(this.btnFinalizar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Location = new System.Drawing.Point(130, 365);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(2);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(71, 31);
            this.btnLimpiar.TabIndex = 6;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(26, 365);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(2);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(67, 31);
            this.btnEliminar.TabIndex = 5;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // lblIVA
            // 
            this.lblIVA.AutoSize = true;
            this.lblIVA.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIVA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblIVA.Location = new System.Drawing.Point(276, 301);
            this.lblIVA.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblIVA.Name = "lblIVA";
            this.lblIVA.Size = new System.Drawing.Size(18, 20);
            this.lblIVA.TabIndex = 4;
            this.lblIVA.Text = "0";
            // 
            // lblFactura
            // 
            this.lblFactura.AutoSize = true;
            this.lblFactura.Location = new System.Drawing.Point(31, 13);
            this.lblFactura.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFactura.Name = "lblFactura";
            this.lblFactura.Size = new System.Drawing.Size(97, 15);
            this.lblFactura.TabIndex = 3;
            this.lblFactura.Text = "Pedido / Factura";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblSubtotal.Location = new System.Drawing.Point(276, 280);
            this.lblSubtotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(18, 20);
            this.lblSubtotal.TabIndex = 2;
            this.lblSubtotal.Text = "0";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.lblTotal.Location = new System.Drawing.Point(276, 327);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(18, 20);
            this.lblTotal.TabIndex = 1;
            this.lblTotal.Text = "0";
            // 
            // dgvPedido
            // 
            this.dgvPedido.AllowUserToAddRows = false;
            this.dgvPedido.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(230)))));
            this.dgvPedido.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvPedido.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvPedido.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvPedido.BackgroundColor = System.Drawing.Color.White;
            this.dgvPedido.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPedido.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPedido.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPedido.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvPedido.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPedido.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProducto,
            this.colSubtotal,
            this.colPrecio,
            this.colCantidad});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(220)))), ((int)(((byte)(203)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPedido.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvPedido.EnableHeadersVisualStyles = false;
            this.dgvPedido.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(220)))), ((int)(((byte)(203)))));
            this.dgvPedido.Location = new System.Drawing.Point(12, 49);
            this.dgvPedido.Margin = new System.Windows.Forms.Padding(2);
            this.dgvPedido.MultiSelect = false;
            this.dgvPedido.Name = "dgvPedido";
            this.dgvPedido.ReadOnly = true;
            this.dgvPedido.RowHeadersVisible = false;
            this.dgvPedido.RowHeadersWidth = 62;
            this.dgvPedido.RowTemplate.Height = 28;
            this.dgvPedido.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPedido.Size = new System.Drawing.Size(358, 207);
            this.dgvPedido.TabIndex = 0;
            // 
            // colProducto
            // 
            this.colProducto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colProducto.FillWeight = 65F;
            this.colProducto.HeaderText = "Producto";
            this.colProducto.MinimumWidth = 8;
            this.colProducto.Name = "colProducto";
            this.colProducto.ReadOnly = true;
            // 
            // colSubtotal
            // 
            this.colSubtotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSubtotal.FillWeight = 80F;
            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.MinimumWidth = 8;
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            // 
            // colPrecio
            // 
            this.colPrecio.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colPrecio.FillWeight = 65F;
            this.colPrecio.HeaderText = "Precio";
            this.colPrecio.MinimumWidth = 8;
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.ReadOnly = true;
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
            // timerFechaHora
            // 
            this.timerFechaHora.Interval = 1000;
            // 
            // picPlatosFuertes
            // 
            this.picPlatosFuertes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picPlatosFuertes.Image = global::FritangaElSaborNica.Properties.Resources.picPlatosFuertes;
            this.picPlatosFuertes.Location = new System.Drawing.Point(-17, 13);
            this.picPlatosFuertes.Margin = new System.Windows.Forms.Padding(2);
            this.picPlatosFuertes.Name = "picPlatosFuertes";
            this.picPlatosFuertes.Size = new System.Drawing.Size(272, 61);
            this.picPlatosFuertes.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPlatosFuertes.TabIndex = 0;
            this.picPlatosFuertes.TabStop = false;
            this.picPlatosFuertes.Click += new System.EventHandler(this.picPlatosFuertes_Click);
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkOrange;
            this.ClientSize = new System.Drawing.Size(1273, 608);
            this.Controls.Add(this.pnlFactura);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlEncabezado);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmPrincipal";
            this.Text = "Fritanga El Sabor Nica - Punto de Venta";
            this.Load += new System.EventHandler(this.FrmPrincipal_Load);
            this.pnlEncabezado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFechaHora)).EndInit();
            this.pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPostres)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBebidas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picTradicionales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFrituras)).EndInit();
            this.pnlFactura.ResumeLayout(false);
            this.pnlFactura.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedido)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPlatosFuertes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Panel pnlFactura;
        private System.Windows.Forms.DataGridView dgvPedido;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.PictureBox picPostres;
        private System.Windows.Forms.PictureBox picBebidas;
        private System.Windows.Forms.PictureBox picTradicionales;
        private System.Windows.Forms.PictureBox picFrituras;
        private System.Windows.Forms.Button btnFinalizar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label lblIVA;
        private System.Windows.Forms.Label lblFactura;
        private System.Windows.Forms.Label lblTotalTitulo;
        private System.Windows.Forms.Label lblIVATitulo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.PictureBox picBanner;
        private System.Windows.Forms.PictureBox picFechaHora;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Timer timerFechaHora;
        private System.Windows.Forms.PictureBox picPlatosFuertes;
    }
}