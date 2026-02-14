using Microsoft.AspNetCore.Mvc;
using TiendaRPG.Developer.DTO;
using TiendaRPG.Developer.Model;
using TiendaRPG.Developer.Service;

namespace TiendaRPG.Developer.Controller
{
    [ApiController]
    [Route("producto")]
    public class ProductoController : ControllerBase
    {
        private readonly ProductoService _service;

        public ProductoController(ProductoService service)
        {
            _service = service;
        }

        //CREAR
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar(ProductosDTO dto)
        {
            try
            {
                ProductosModel producto = await _service.Registrar(dto);
                return Created("", producto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }

        //OBTENER POR ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obtener(int id)
        {
            try
            {
                ProductosModel? producto = await _service.Obtener(id);

                if (producto == null)
                    return NotFound("Producto no encontrado");

                return Ok(producto);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }
        // OBTENER TODOS
        [HttpGet("todos")]
        public async Task<IActionResult> ObtenerTodos()
        {
            try
            {
                return Ok(await _service.ObtenerTodos());
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }
        //ACTUALIZAR TODOS LOS CAMPOS
        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(int id, ProductosDTO dto)
        {
            try
            {
                ProductosModel producto = await _service.Editar(id, dto);
                return Ok(producto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }
        //BORRAR
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _service.Eliminar(id);
                return Ok("Producto eliminado");
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}
