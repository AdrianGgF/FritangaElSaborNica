using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace FritangaElSaborNica.Forms
{
    public partial class FrmComprobante : Form
    {
        private static int contadorComprobantes = 0;
        public FrmComprobante()
        {
            InitializeComponent();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Constructor que recibe los datos de la venta
        public FrmComprobante(
            string nombreCliente,
            DataGridView pedido,
            decimal subtotal,
            decimal iva,
            decimal total) : this()
        {
            // Datos del cliente
            lblNombreCliente.Text = nombreCliente;

            // Número consecutivo del comprobante
            contadorComprobantes++;

            lblNumeroComprobante.Text =
                contadorComprobantes.ToString("D6");

            // Fecha y hora
            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblHora.Text = DateTime.Now.ToString("hh:mm:ss tt");

            // Limpiamos el detalle
            dgvDetalleComprobante.Rows.Clear();

            // Copiamos los productos del pedido
            int numero = 1;

            foreach (DataGridViewRow fila in pedido.Rows)
            {
                string nombre = Convert.ToString(
                    fila.Cells["Nombre"].Value
                );

                decimal precio = Convert.ToDecimal(
                    fila.Cells["Precio"].Value
                );

                int cantidad = Convert.ToInt32(
                    fila.Cells["Cantidad"].Value
                );

                decimal subtotalProducto = Convert.ToDecimal(
                    fila.Cells["Subtotal"].Value
                );

                dgvDetalleComprobante.Rows.Add(
                    numero,
                    nombre,
                    cantidad,
                    precio.ToString("C2"),
                    subtotalProducto.ToString("C2")
                );

                numero++;
            }

            // Mostramos los totales
            lblSubtotal.Text = subtotal.ToString("C2");
            lblIVA.Text = iva.ToString("C2");
            lblTotal.Text = total.ToString("C2");

            // Ajustamos el tamaño del comprobante
            AjustarAlturaDetalle();
        }

        // Ajusta la altura según la cantidad de productos
        private void AjustarAlturaDetalle()
        {
            // Calcular altura del encabezado y las filas
            int alturaEncabezado = dgvDetalleComprobante.ColumnHeadersHeight;

            int alturaFilas =
                dgvDetalleComprobante.Rows.GetRowsHeight(
                    DataGridViewElementStates.Visible
                );

            // Ajustar altura de la tabla
            dgvDetalleComprobante.Height =
                alturaEncabezado + alturaFilas + 5;

            // Ajustar el contenedor de la tabla
            gbTituloDetalle.Height =
                dgvDetalleComprobante.Bottom + 25;

            // Mover el panel de totales debajo de la tabla
            pnlTotales.Top =
                gbTituloDetalle.Bottom + 15;

            // Ajustar altura del formulario
            this.ClientSize = new Size(
                this.ClientSize.Width,
                pnlTotales.Bottom + 15
            );
        }
    }
}
