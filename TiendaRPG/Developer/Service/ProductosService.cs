using Microsoft.EntityFrameworkCore;
using TiendaRPG.Developer.Data;
using TiendaRPG.Developer.DTO;
using TiendaRPG.Developer.Model;

/// Esta clase se encarga de implementar la lógica de negocio para manejar los productos en la aplicación.
namespace TiendaRPG.Developer.Service
{
    public class ProductoService
    {
        /// El contexto de la base de datos para acceder a los productos.
        private readonly AppDbContext _context;

        /// El constructor recibe el contexto de la base de datos a través de la inyección de dependencias.
        public ProductoService(AppDbContext context)
        {
            _context = context;
        }

        /// Este método se encarga de registrar un nuevo producto en la base de datos.
        public async Task<ProductosModel> Registrar(ProductosDTO dto)
        {
            if (await _context.ProductosDB
                .AnyAsync(p => p.Nombre == dto.Nombre))
                throw new ArgumentException("Producto ya existe");

            //Cualquiera de las 2 formas está bien, la primera es más concisa pero la segunda es más clara y fácil de leer.
            ProductosModel producto = new ProductosModel(dto.IdProveedores, dto.Nombre, dto.Descripcion, dto.Precio, dto.Stock);

            //ProductosModel producto = new ProductosModel
            //{
            //    IdProveedores = dto.IdProveedores,
            //    Nombre = dto.Nombre,
            //    Descripcion = dto.Descripcion,
            //    Precio = dto.Precio,
            //    Stock = dto.Stock
            //};

            _context.ProductosDB.Add(producto);
            await _context.SaveChangesAsync();

            return producto;
        }

        // Este método se encarga de obtener un producto por su ID desde la base de datos.
        public async Task<ProductosModel?> Obtener(int id)
            => await _context.ProductosDB.FindAsync(id);

        // Este método se encarga de obtener todos los productos desde la base de datos y devolverlos como una lista de DTOs.
        public async Task<List<ProductosDTO>> ObtenerTodos()
            => await _context.ProductosDB
                .Select(prod => new ProductosDTO(
                    prod.Id,
                    prod.IdProveedores,
                    prod.Nombre,
                    prod.Descripcion,
                    prod.Precio,
                    prod.Stock))
        .ToListAsync();

        // Este método se encarga de editar un producto existente en la base de datos.
        public async Task<ProductosModel> Editar(int id, ProductosDTO dto)
        {
            var producto = await _context.ProductosDB.FindAsync(id)
                ?? throw new ArgumentException("Producto no encontrado");

            producto.IdProveedores = dto.IdProveedores;
            producto.Nombre = dto.Nombre;
            producto.Descripcion = dto.Descripcion;
            producto.Precio = dto.Precio;
            producto.Stock = dto.Stock;

            await _context.SaveChangesAsync();
            return producto;
        }

        // Este método se encarga de eliminar un producto existente en la base de datos.
        public async Task Eliminar(int id)
        {
            var producto = await _context.ProductosDB.FindAsync(id)
                ?? throw new ArgumentException("Producto no encontrado");

            _context.ProductosDB.Remove(producto);
            await _context.SaveChangesAsync();
        }
    }
}
