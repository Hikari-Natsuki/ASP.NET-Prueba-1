namespace TiendaRPG.Developer.DTO
{
    /// Esta clase es un DTO (Data Transfer Object) que se utiliza para transferir datos entre capas de la aplicación.
    public record ProductosDTO(int Id, int IdProveedores, string Nombre, string? Descripcion, float Precio, int Stock)
    {
    }
}
