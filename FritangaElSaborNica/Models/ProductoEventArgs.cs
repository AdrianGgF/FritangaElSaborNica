using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FritangaElSaborNica.Models
{
    // Esta clase transporta el producto seleccionado
    // desde el UserControl hacia FrmPrincipal.
    public class ProductoEventArgs : EventArgs
    {
        public Producto ProductoSeleccionado { get; set; }

        public ProductoEventArgs(Producto producto)
        {
            ProductoSeleccionado = producto;
        }
    }
}
