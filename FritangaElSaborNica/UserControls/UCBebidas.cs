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
    public partial class UCBebidas : UserControl
    {
        // Evento que notificara cuando se seleccione un producto
        public event EventHandler<ProductoEventArgs> ProductoSeleccionado;
        public UCBebidas()
        {
            InitializeComponent();
            CargarProductos();
        }

        // Metodo para cargar las bebidas
        private void CargarProductos()
        {
            List<Producto> productos = new List<Producto>()
            {
                new Producto(16, "Coca Cola", 35, "Bebidas"),
                new Producto(17, "Fanta", 35, "Bebidas"),
                new Producto(18, "Jugo Natural", 50, "Bebidas"),
                new Producto(19, "Agua", 25, "Bebidas"),
                new Producto(20, "Café", 30, "Bebidas")
            };
            foreach (Producto producto in productos)
            {
                CrearTarjeta(producto);
            }
        }

        // Mtodo para crear la tarjeta visual de cada bebida
        private void CrearTarjeta(Producto producto)
        {
            // Panel que representa la tarjeta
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
                case 16:
                    imagenProducto = Properties.Resources.coca_cola;
                    break;

                case 17:
                    imagenProducto = Properties.Resources.fanta;
                    break;

                case 18:
                    imagenProducto = Properties.Resources.jugos_naturales;
                    break;

                case 19:
                    imagenProducto = Properties.Resources.agua;
                    break;

                case 20:
                    imagenProducto = Properties.Resources.cafe;
                    break;
            }

            // Asignamos la imagen al PictureBox
            if (imagenProducto != null)
            {
                picProducto.Image = imagenProducto;
            }

            // Label para el nombre de la bebida
            Label lblNombre = new Label();

            lblNombre.Text = producto.Nombre;
            lblNombre.Location = new Point(10, 160);
            lblNombre.Width = 200;
            lblNombre.Height = 25;
            lblNombre.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblNombre.ForeColor = Color.FromArgb(51, 51, 51);
            lblNombre.TextAlign = ContentAlignment.MiddleLeft;

            // Label para mostrar el precio
            Label lblPrecio = new Label();

            lblPrecio.Text = "C$ " + producto.Precio.ToString("N2");
            lblPrecio.Location = new Point(10, 188);
            lblPrecio.Width = 200;
            lblPrecio.Height = 25;
            lblPrecio.Font = new Font("Segoe UI", 9);
            lblPrecio.ForeColor = Color.FromArgb(109, 27, 34);
            lblPrecio.TextAlign = ContentAlignment.MiddleLeft;

            // Botón para agregar la bebida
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

            // Evento para agregar la bebida a la factura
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
