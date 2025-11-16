using Microsoft.AspNetCore.Mvc;
using MiProyecto.Repositorios; 
using TiendaApi.Models; 
using System.Collections.Generic;

[ApiController]
[Route("api")] 
public class ProductosController : ControllerBase
{
    private readonly ProductoRepository _productoRepository; 
    

    public ProductosController(ProductoRepository repository) 
    {

        _productoRepository = repository; 
    }


    [HttpPost("Producto")]
    public ActionResult<string> CreateProducto([FromBody] Producto nuevoProducto)
    {
        if (nuevoProducto == null)
            return BadRequest("El producto no puede ser nulo.");
        

        if (string.IsNullOrEmpty(nuevoProducto.Descripcion))
            return BadRequest("La descripcion es obligatoria");

        if (nuevoProducto.Precio < 0)
            return BadRequest("El precio no puede ser negativo");

        _productoRepository.CrearProducto(nuevoProducto); 
        
        return Ok("Producto dado de alta exitosamente");
    }

    [HttpPut("Producto/{id}")]
    public IActionResult UpdateProducto(int id, [FromBody] Producto productoModificado)
    {
        var productoExistente = _productoRepository.GetDetallesProducto(id); 

        if (productoExistente == null)
            return NotFound("No se encontro el producto");

        
        if (string.IsNullOrEmpty(productoModificado.Descripcion))
            return BadRequest("La descripcion es obligatoria");

        if (productoModificado.Precio < 0)
            return BadRequest("El precio no puede ser negativo");

        _productoRepository.Modificar(id, productoModificado); 
        
        return Ok("Producto modificado con exito");
    }

    [HttpGet("Producto")]
    public ActionResult<List<Producto>> GetProductos()
    {
        List<Producto> listProductos = _productoRepository.ListarProductos(); 
        return Ok(listProductos);
    }

    [HttpGet("Producto/{id}")]
    public ActionResult<Producto> GetProductoPorId(int id)
    {
        var producto = _productoRepository.GetDetallesProducto(id); 

        if (producto == null || producto.IdProducto == 0)
            return NotFound("Producto no encontrado");

        return Ok(producto);
    }

    [HttpDelete("Producto/{id}")]
    public ActionResult DeleteProducto(int id)
    {
        var producto = _productoRepository.GetDetallesProducto(id); 

        if (producto == null || producto.IdProducto == 0)
            return NotFound("Producto no encontrado");

        bool eliminado = _productoRepository.EliminarProductoPorId(id);
        
        if (eliminado)
        {
            return Ok("Producto eliminado"); 
        }
        
        return BadRequest("Hubo un error al intentar eliminar el producto.");
    }
}  