using Microsoft.AspNetCore.Mvc;
using MiProyecto.Repositorios; 
using TiendaApi.Models; 
using System.Collections.Generic;

[ApiController]
[Route("api")] 
public class PresupuestosController : ControllerBase
{
    private readonly PresupuestoRepository presupuestoRepository;
    

    public PresupuestosController(PresupuestoRepository repository) 
    {
        presupuestoRepository = repository; 
    }


    [HttpPost("Presupuesto")]
    public ActionResult<string> CrearPresupuesto([FromBody] Presupuesto nuevoPresupuesto)
    {
        if (nuevoPresupuesto == null)
            return BadRequest("El presupuesto no puede ser nulo.");
        presupuestoRepository.CrearPresupuesto(nuevoPresupuesto); 
        
        return Ok($"Presupuesto creado con el ID: {nuevoPresupuesto.IdPresupuesto}");
    }

    [HttpPost("Presupuesto/{idPresupuesto}/ProductoDetalle")]
    public ActionResult<string> AgregarProductoDetalle(int idPresupuesto, [FromBody] PresupuestoDetalle nuevoDetalle)
    {
        presupuestoRepository.AgregarProductoAPresupuesto(
            idPresupuesto, 
            nuevoDetalle.Producto.IdProducto, 
            nuevoDetalle.Cantidad     
        ); 

        return Ok($"Producto {nuevoDetalle.Producto.Descripcion} agregado al Presupuesto {idPresupuesto}.");
    }

    [HttpGet("Presupuesto/{id}")]
    public ActionResult<Presupuesto> GetPresupuestoPorId(int id)
    {
        var presupuesto = presupuestoRepository.GetPresupuestoPorId(id); 

        if (presupuesto == null || presupuesto.IdPresupuesto == 0)
            return NotFound("Presupuesto no encontrado");

        return Ok(presupuesto); 
    }

    [HttpGet("Presupuesto")]
    public ActionResult<List<Presupuesto>> ListarPresupuestos()
    {
        List<Presupuesto> listPresupuestos = presupuestoRepository.ListarPresupuestos(); 
        
        return Ok(listPresupuestos);
    }

    [HttpDelete("Presupuesto/{id}")]
    public ActionResult EliminarPresupuesto(int id)
    {
        var presupuesto = presupuestoRepository.GetPresupuestoPorId(id);

        if (presupuesto == null || presupuesto.IdPresupuesto == 0)
            return NotFound("Presupuesto no encontrado");

        bool eliminado = presupuestoRepository.EliminarPresupuestoPorId(id);
        
        if (eliminado)
        {
            return NoContent(); 
        }
        
        return BadRequest("Hubo un error al intentar eliminar el presupuesto.");
    }
}