using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TiendaRPG.Developer.Model;


namespace TiendaRPG.Developer.Data
{
    /**Esta clase se encarga de definir el contexto de la base de datos, es decir, 
     * las tablas y sus relaciones. En este caso, se define una tabla llamada "Productos"
     * que corresponde a la clase "ProductosModel". La clase hereda de DbContext, 
     * lo que permite utilizar Entity Framework Core para interactuar con la base de datos. 
     * El constructor recibe opciones de configuración para establecer la conexión con la base de datos.
    */
    public class AppDbContext : DbContext
    {
        // El constructor recibe opciones de configuración para establecer la conexión con la base de datos.
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

        // Esta propiedad representa la tabla "Productos" en la base de datos,
        // y se utiliza para realizar operaciones CRUD (Crear, Leer, Actualizar, Eliminar) sobre los productos.
        public DbSet<ProductosModel> ProductosDB => Set<ProductosModel>();
    }
}
