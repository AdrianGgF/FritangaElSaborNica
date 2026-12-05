using FritangaElSaborNica.Models;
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

namespace FritangaElSaborNica.UserControls
{
    public partial class UCPlatillosTradicionales : UserControl
    {

        // Evento que notificará cuando se seleccione un producto
        public event EventHandler<ProductoEventArgs> ProductoSeleccionado;

        public UCPlatillosTradicionales()
        {
            InitializeComponent();

            // Cargamos los platillos al iniciar
            CargarProductos();
        }
        private void CargarProductos()
        {
            List<Producto> productos = new List<Producto>()
            {
                new Producto(11, "Vigorón", 120, "Platillos Tradicionales"),
                new Producto(12, "Nacatamal", 80, "Platillos Tradicionales"),
                new Producto(13, "Indio Viejo", 150, "Platillos Tradicionales"),
                new Producto(14, "Baho", 180, "Platillos Tradicionales"),
                new Producto(15, "Sopa de Res", 160, "Platillos Tradicionales")
            };

            foreach (Producto producto in productos)
            {
                CrearTarjeta(producto);
            }
        }

        // Método que crea la tarjeta del producto
        private void CrearTarjeta(Producto producto)
        {
            // Panel de la tarjeta
            Panel tarjeta = new Panel();

            tarjeta.Width = 220;
            tarjeta.Height = 280;
            tarjeta.BorderStyle = BorderStyle.FixedSingle;
            tarjeta.Margin = new Padding(2, 2, 2, 2);
            tarjeta.BackColor = Color.FromArgb(245, 245, 220);

            // PictureBox para mostrar la imagen
            PictureBox picProducto = new PictureBox();

            picProducto.Width = 200;
            picProducto.Height = 140;
            picProducto.Location = new Point(10, 10);
            picProducto.SizeMode = PictureBoxSizeMode.Zoom;

            // Seleccionamos la imagen desde los recursos del proyecto
            Image imagenProducto = null;

            switch (producto.Id)
            {
                case 11:
                    imagenProducto = Properties.Resources.vigoron;
                    break;

                case 12:
                    imagenProducto = Properties.Resources.nacatamal;
                    break;

                case 13:
                    imagenProducto = Properties.Resources.indio_viejo;
                    break;

                case 14:
                    imagenProducto = Properties.Resources.baho;
                    break;

                case 15:
                    imagenProducto = Properties.Resources.sopa_res;
                    break;
            }

            // Asignamos la imagen al PictureBox
            if (imagenProducto != null)
            {
                picProducto.Image = imagenProducto;
            }

            // Label para el nombre
            Label lblNombre = new Label();

            lblNombre.Text = producto.Nombre;
            lblNombre.Location = new Point(10, 160);
            lblNombre.Width = 200;
            lblNombre.Height = 25;
            lblNombre.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblNombre.ForeColor = Color.FromArgb(51, 51, 51);
            lblNombre.TextAlign = ContentAlignment.MiddleLeft;

            // Label para el precio
            Label lblPrecio = new Label();

            lblPrecio.Text = "C$ " + producto.Precio.ToString("N2");
            lblPrecio.Location = new Point(10, 188);
            lblPrecio.Width = 200;
            lblPrecio.Height = 25;
            lblPrecio.Font = new Font("Segoe UI", 9);
            lblPrecio.ForeColor = Color.FromArgb(109, 27, 34);
            lblPrecio.TextAlign = ContentAlignment.MiddleLeft;

            // Botón para agregar el producto
            Button btnAgregar = new Button();

            btnAgregar.Text = "Agregar";
            btnAgregar.Location = new Point(10, 225);
            btnAgregar.Width = 200;
            btnAgregar.Height = 40;

            // Diseño del botón
            btnAgregar.BackColor = Color.FromArgb(109, 27, 34);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.FlatAppearance.BorderColor = Color.FromArgb(212, 175, 55);
            btnAgregar.FlatAppearance.BorderSize = 1;
            btnAgregar.UseVisualStyleBackColor = false;

            // Evento para agregar el producto a la factura
            btnAgregar.Click += (sender, e) =>
            {
                ProductoSeleccionado?.Invoke(
                    this,
                    new ProductoEventArgs(producto)
                );
            };

            // Agregamos los controles a la tarjeta
            tarjeta.Controls.Add(picProducto);
            tarjeta.Controls.Add(lblNombre);
            tarjeta.Controls.Add(lblPrecio);
            tarjeta.Controls.Add(btnAgregar);

            // Agregamos la tarjeta al FlowLayoutPanel
            flpProductos.Controls.Add(tarjeta);
        }

    }
}
