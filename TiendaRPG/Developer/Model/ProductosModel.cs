using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaRPG.Developer.Model
{
    /// Esta clase representa el modelo de datos para los productos en la aplicación.
    public class ProductosModel
    {
        [Key]
        public int Id { get; set; }

        [Column("id_proveedores")]
        public int IdProveedores { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public float Precio { get; set; }

        public int Stock { get; set; }

        public ProductosModel(int idProveedores, string nombre, string? descripcion, float precio, int stock)
        {
            IdProveedores = idProveedores;
            Nombre = nombre;
            Descripcion = descripcion;
            Precio = precio;
            Stock = stock;
        }
        public ProductosModel()
        {
        }
    }
}
