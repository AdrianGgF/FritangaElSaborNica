using FritangaElSaborNica.Models;
using FritangaElSaborNica.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace FritangaElSaborNica.Forms
{
    public partial class FrmPrincipal : Form
    {

        public FrmPrincipal()
        {
            InitializeComponent();
            picPlatosFuertes_Click(this, EventArgs.Empty);

            // Configuración inicial del sistema
            CargarImagenesMenu();
            ConfigurarFactura();
            CargarLogo();

            // Configuración de fecha y hora
            horaYfechaPic();
            ConfigurarReloj();

            // Eventos de selección de categorías
            picPlatosFuertes.Click += picPlatosFuertes_Click;
            picFrituras.Click += picFrituras_Click;
            picTradicionales.Click += picTradicionales_Click;
            picBebidas.Click += picBebidas_Click;
            picPostres.Click += picPostres_Click;
        }

        // NAVEGACIoN ENTRE CATEGORÍAS
        // Muestra el UserControl seleccionado en el panel central
        // y conecta su evento con el método que agrega productos a la factura.
        private void MostrarControl(UserControl control)
        {
            // Limpiamos el panel central
            pnlContenido.Controls.Clear();

            // Ajustamos el control al tamaño del panel
            control.Dock = DockStyle.Fill;

            // Conectamos el evento de selección de productos
            if (control is UCPlatosFuertes platos)
                platos.ProductoSeleccionado += AgregarProductoFactura;

            if (control is UCFrituras frituras)
                frituras.ProductoSeleccionado += AgregarProductoFactura;

            if (control is UCPlatillosTradicionales tradicionales)
                tradicionales.ProductoSeleccionado += AgregarProductoFactura;

            if (control is UCBebidas bebidas)
                bebidas.ProductoSeleccionado += AgregarProductoFactura;

            if (control is UCPostres postres)
                postres.ProductoSeleccionado += AgregarProductoFactura;

            // Agregamos el UserControl al panel central
            pnlContenido.Controls.Add(control);
        }

        // Eventos para mostrar cada categoría
        private void picPlatosFuertes_Click(object sender, EventArgs e)
        {
            MostrarControl(new UCPlatosFuertes());
        }

        private void picFrituras_Click(object sender, EventArgs e)
        {
            MostrarControl(new UCFrituras());
        }

        private void picTradicionales_Click(object sender, EventArgs e)
        {
            MostrarControl(new UCPlatillosTradicionales());
        }

        private void picBebidas_Click(object sender, EventArgs e)
        {
            MostrarControl(new UCBebidas());
        }

        private void picPostres_Click(object sender, EventArgs e)
        {
            MostrarControl(new UCPostres());
        }


        // CONFIGURACION DE LA FACTURA
        // Configura las columnas y propiedades del DataGridView
        private void ConfigurarFactura()
        {
            // Limpiamos las columnas existentes
            dgvPedido.Columns.Clear();
            // Configuracion general del DataGridView
            dgvPedido.AllowUserToAddRows = false;
            dgvPedido.AllowUserToDeleteRows = true;
            dgvPedido.ReadOnly = true;
            dgvPedido.RowHeadersVisible = false;
            dgvPedido.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            // Columna para guardar el ID del producto
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.Name = "Id";
            colId.Visible = false;
            dgvPedido.Columns.Add(colId);
            //Columnas visibles de la factura
            dgvPedido.Columns.Add("Nombre", "Producto");
            dgvPedido.Columns.Add("Precio", "Precio");
            dgvPedido.Columns.Add("Cantidad", "Cantidad");
            dgvPedido.Columns.Add("Subtotal", "Subtotal");
        }


        // GESTIÓN DE PRODUCTOS EN LA FACTURA
        // Recibe el producto seleccionado desde cualquier categoría.
        // Si ya existe en la factura, aumenta su cantidad;
        // de lo contrario, agrega una nueva fila.
        private void AgregarProductoFactura(object sender, ProductoEventArgs e)
        {
            Producto producto = e.ProductoSeleccionado;

            bool productoExiste = false;

            foreach (DataGridViewRow fila in dgvPedido.Rows)
            {
                if (Convert.ToInt32(fila.Cells["Id"].Value) == producto.Id)
                {
                    int cantidad = Convert.ToInt32(
                        fila.Cells["Cantidad"].Value
                    );

                    cantidad++;

                    fila.Cells["Cantidad"].Value = cantidad;

                    decimal subtotalFila = producto.Precio * cantidad;

                    fila.Cells["Subtotal"].Value = subtotalFila;

                    productoExiste = true;

                    break;
                }
            }

            // Si el producto no existe agregamos una nueva fila
            if (!productoExiste)
            {
                dgvPedido.Rows.Add(
                    producto.Id,
                    producto.Nombre,
                    producto.Precio,
                    1,
                    producto.Precio
                );
            }

            CalcularTotales();
        }

        // Calcula el subtotal general, el IVA y el total de la factura
        private void CalcularTotales()
        {
            decimal subtotal = 0;

            // Sumamos los subtotales de todos los productos
            foreach (DataGridViewRow fila in dgvPedido.Rows)
            {
                subtotal += Convert.ToDecimal(
                    fila.Cells["Subtotal"].Value
                );
            }

            // Claculo de el IVA del 15%
            decimal iva = subtotal * 0.15m;

            // Calculamos el total a pagar
            decimal total = subtotal + iva;

            // Mostramos los resultados en los Labels
            lblSubtotal.Text = subtotal.ToString("N2");
            lblIVA.Text = iva.ToString("N2");
            lblTotal.Text = total.ToString("N2");
        }


        // BOTONES DE LA FACTURA
        // Elimina un producto seleccionado de la factura
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Verificamos si hay una fila seleccionada
            if (dgvPedido.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Selecciona un producto del pedido para eliminar.",
                    "Eliminar producto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Solicitamos confirmación antes de eliminar
            DialogResult respuesta = MessageBox.Show(
                "¿Deseas eliminar el producto seleccionado?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                // Eliminamos solamente la fila seleccionada
                dgvPedido.Rows.Remove(dgvPedido.SelectedRows[0]);

                // Actualizamos los totales
                CalcularTotales();
            }
        }

        // Carga las imágenes correspondientes al menú lateral
        private void CargarImagenesMenu()
        {
            picPlatosFuertes.Image = Properties.Resources.picPlatosFuertes;
            picFrituras.Image = Properties.Resources.picFrituras;
            picTradicionales.Image = Properties.Resources.picTradicionales;
            picBebidas.Image = Properties.Resources.picBebidas;
            picPostres.Image = Properties.Resources.picPostres;

            // Ajustamos las imágenes al tamaño de los PictureBox
            picPlatosFuertes.SizeMode = PictureBoxSizeMode.Zoom;
            picFrituras.SizeMode = PictureBoxSizeMode.Zoom;
            picTradicionales.SizeMode = PictureBoxSizeMode.Zoom;
            picBebidas.SizeMode = PictureBoxSizeMode.Zoom;
            picPostres.SizeMode = PictureBoxSizeMode.Zoom;

            // Indicamos que las imágenes son elementos interactivos
            picPlatosFuertes.Cursor = Cursors.Hand;
            picFrituras.Cursor = Cursors.Hand;
            picTradicionales.Cursor = Cursors.Hand;
            picBebidas.Cursor = Cursors.Hand;
            picPostres.Cursor = Cursors.Hand;
        }

        // Carga las imágenes del encabezado desde los recursos internos
        private void CargarLogo()
        {
            picLogo.Image = Properties.Resources.logo_fritanga;
            picBanner.Image = Properties.Resources.banner_nicaragua;
            picFechaHora.Image = Properties.Resources.banner_fecha_hora;

            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picBanner.SizeMode = PictureBoxSizeMode.StretchImage;
            picFechaHora.SizeMode = PictureBoxSizeMode.StretchImage;

            picLogo.Visible = true;
            picBanner.Visible = true;
            picFechaHora.Visible = true;
        }


        // FECHA Y HORA
        // Actualiza los Labels con la fecha y hora actuales
        private void ActualizarFechaHora()
        {
            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblHora.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        // Configura el Timer para actualizar el reloj cada segundo
        private void ConfigurarReloj()
        {
            timerFechaHora.Interval = 1000;

            timerFechaHora.Tick += (sender, e) =>
            {
                ActualizarFechaHora();
            };

            timerFechaHora.Start();

            // Mostramos la fecha y hora inmediatamente
            ActualizarFechaHora();
        }

        // Coloca y configura los Labels sobre el banner de fecha y hora
        private void horaYfechaPic()
        {
            picFechaHora.Controls.Add(lblFecha);
            picFechaHora.Controls.Add(lblHora);

            // Configuración del Label de fecha
            lblFecha.Location = new Point(255,50);
            lblFecha.Size = new Size(115, 25);
            lblFecha.BackColor = Color.Transparent;
            lblFecha.ForeColor = Color.FromArgb(109, 27, 34);
            lblFecha.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblFecha.TextAlign = ContentAlignment.MiddleCenter;

            // Configuración del Label de hora
            lblHora.Location = new Point(255, 115);
            lblHora.Size = new Size(125, 25);
            lblHora.BackColor = Color.Transparent;
            lblHora.ForeColor = Color.FromArgb(109, 27, 34);
            lblHora.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblHora.TextAlign = ContentAlignment.MiddleCenter;

            // Aseguramos que los Labels queden visibles sobre la imagen
            lblFecha.BringToFront();
            lblHora.BringToFront();
        }


        // EVENTOS creados por el; DISEÑADOR
        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
        }

        private void picLogo_Click(object sender, EventArgs e)
        {
        }

        private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pnlContenido_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Verificamos si hay productos en el pedido
            if (dgvPedido.Rows.Count == 0)
            {
                MessageBox.Show(
                    "La factura ya está vacía.",
                    "Limpiar factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            // Confirmamos antes de limpiar la factura
            DialogResult respuesta = MessageBox.Show(
                "¿Deseas eliminar todos los productos de la factura?",
                "Confirmar limpieza",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                // Eliminamos todos los productos
                dgvPedido.Rows.Clear();

                // Restablecemos los totales
                CalcularTotales();
            }
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            // Verificamos que existan productos
            if (dgvPedido.Rows.Count == 0)
            {
                MessageBox.Show(
                    "No hay productos en la factura.",
                    "Finalizar venta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Solicitamos el nombre del cliente
            string nombreCliente = SolicitarNombreCliente();

            if (string.IsNullOrWhiteSpace(nombreCliente))
            {
                return;
            }

            // Calculamos los totales
            decimal subtotal = 0;

            foreach (DataGridViewRow fila in dgvPedido.Rows)
            {
                subtotal += Convert.ToDecimal(
                    fila.Cells["Subtotal"].Value
                );
            }

            decimal iva = subtotal * 0.15m;
            decimal total = subtotal + iva;

            // Abrimos el comprobante
            FrmComprobante comprobante = new FrmComprobante(
                nombreCliente,
                dgvPedido,
                subtotal,
                iva,
                total
            );

            comprobante.ShowDialog();
        }

        // Este metodo me permite solicitar el nombre del cliente mediante una ventana emergente
        // y devolver el nombre que haya ingresado.
        private string SolicitarNombreCliente()
        {
            // Creo un nuevo formulario para mostrar la ventana de datos del cliente.
            Form ventana = new Form();

            // Configuro las propiedades de la ventana.
            ventana.Text = "Datos del cliente";
            ventana.Size = new Size(350, 170);
            ventana.StartPosition = FormStartPosition.CenterParent;
            ventana.FormBorderStyle = FormBorderStyle.FixedDialog;
            ventana.MaximizeBox = false;
            ventana.MinimizeBox = false;

            // Creo un Label para indicarle al usuario que debe ingresar el nombre.
            Label lblPregunta = new Label();
            lblPregunta.Text = "Ingresa el nombre del cliente:";
            lblPregunta.Location = new Point(20, 15);
            lblPregunta.AutoSize = true;

            // Creo un TextBox donde el usuario podrá escribir el nombre del cliente.
            TextBox txtNombre = new TextBox();
            txtNombre.Location = new Point(20, 45);
            txtNombre.Width = 290;

            // Creo el botón Aceptar para confirmar el nombre ingresado.
            Button btnAceptar = new Button();
            btnAceptar.Text = "Aceptar";
            btnAceptar.Location = new Point(55, 85);
            btnAceptar.DialogResult = DialogResult.OK;

            // Creo el botón Cancelar para cerrar la ventana sin confirmar los datos.
            Button btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(180, 85);
            btnCancelar.DialogResult = DialogResult.Cancel;

            // Agrego todos los controles que creé anteriormente al formulario.
            ventana.Controls.Add(lblPregunta);
            ventana.Controls.Add(txtNombre);
            ventana.Controls.Add(btnAceptar);
            ventana.Controls.Add(btnCancelar);

            // Configuro Enter para aceptar y Escape para cancelar.
            ventana.AcceptButton = btnAceptar;
            ventana.CancelButton = btnCancelar;

            // Muestro la ventana y compruebo si el usuario presionó Aceptar.
            if (ventana.ShowDialog(this) == DialogResult.OK)
            {
                return txtNombre.Text.Trim();
            }
            return "";
        }
    }
}

