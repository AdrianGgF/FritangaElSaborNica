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
    public partial class UCFrituras : UserControl
    {

        // Evento que notificará cuando se seleccione un producto
        public event EventHandler<ProductoEventArgs> ProductoSeleccionado;

        public UCFrituras()
        {
            InitializeComponent();
            CargarProductos();
        }

        private void UCFrituras_Load(object sender, EventArgs e)
        {

        }
        // Método encargado de cargar los productos
        private void CargarProductos()
        {
            List<Producto> productos = new List<Producto>()
            {
                new Producto(6, "Tajadas con Queso", 80, "Frituras"),
                new Producto(7, "Tacos", 60, "Frituras"),
                new Producto(8, "Enchiladas", 50, "Frituras"),
                new Producto(9, "Maduro Frito", 40, "Frituras"),
                new Producto(10, "Quesillo", 70, "Frituras")
            };

            foreach (Producto producto in productos)
            {
                CrearTarjeta(producto);
            }
        }

        // Método que crea la tarjeta visual de cada producto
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

            // Seleccionamos la imagen según el ID
            Image imagenProducto = null;

            switch (producto.Id)
            {
                case 6:
                    imagenProducto = Properties.Resources.tajadas_queso;
                    break;

                case 7:
                    imagenProducto = Properties.Resources.tacos;
                    break;

                case 8:
                    imagenProducto = Properties.Resources.enchiladas;
                    break;

                case 9:
                    imagenProducto = Properties.Resources.maduro_frito;
                    break;

                case 10:
                    imagenProducto = Properties.Resources.quesillo;
                    break;
            }

            // Asignamos la imagen al PictureBox
            if (imagenProducto != null)
            {
                picProducto.Image = imagenProducto;
            }

            

            // Label para mostrar el nombre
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
