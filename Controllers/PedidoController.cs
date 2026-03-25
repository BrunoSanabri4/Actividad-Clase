using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_api.Data;
using Proyecto_api.Models;

namespace Proyecto_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        private readonly PedidosDbContext _context;

        public PedidoController(PedidosDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult GetPedidos()
        {
            return Ok(_context.Pedidos.ToList());
        }
        
        [HttpGet("{id}")]
        public ActionResult<Pedido> GetPedido(int id)
        {
            var pedido = _context.Pedidos.FirstOrDefault(p => p.Id == id);

            if (pedido == null)
                return NoContent();

            return Ok(pedido);
        }

        [HttpPost]
        public ActionResult CreatePedido(Pedido pedido)
        {
            if (string.IsNullOrWhiteSpace(pedido.NombreCliente))
                return BadRequest("El nombre del cliente es obligatorio");
            if (string.IsNullOrWhiteSpace(pedido.Telefono))
                return BadRequest("El telefono es obligatorio");
            if (string.IsNullOrWhiteSpace(pedido.Direccion))
                return BadRequest("La direccion es obligatoria");
            if (string.IsNullOrWhiteSpace(pedido.Detalle))
                return BadRequest("El detalle no puede estar vacio");
            if (pedido.Total < 0)
                return BadRequest("El total tiene que ser mayor a 0");

            _context.Pedidos.Add(pedido);
            _context.SaveChanges();


            return CreatedAtAction(nameof(GetPedido), new { id = pedido.Id }, pedido);
        }

        [HttpPut("{id}")]
        public ActionResult UpdatePedido(int id, Pedido pedido)
        {
            var pedidoObj = _context.Pedidos.FirstOrDefault(p => p.Id == id);

            if (pedidoObj == null)
                return NotFound("Pedido no encontrado");

            if (string.IsNullOrWhiteSpace(pedido.NombreCliente))
                return BadRequest("El nombre del cliente es obligatorio");
            if (string.IsNullOrWhiteSpace(pedido.Telefono))
                return BadRequest("El telefono es obligatorio");
            if (string.IsNullOrWhiteSpace(pedido.Direccion))
                return BadRequest("La direccion es obligatoria");
            if (string.IsNullOrWhiteSpace(pedido.Detalle))
                return BadRequest("El detalle no puede estar vacio");
            if (pedido.Total < 0)
                return BadRequest("El total tiene que ser mayor a 0");
            if (string.IsNullOrWhiteSpace(pedido.Estado))
                return BadRequest("El estado es obligatorio");

            pedidoObj.NombreCliente = pedido.NombreCliente;
            pedidoObj.Direccion = pedido.Direccion;
            pedidoObj.Telefono = pedido.Telefono;
            pedidoObj.Detalle = pedido.Detalle;
            pedidoObj.Total = pedido.Total;
            pedidoObj.Estado = pedido.Estado;

            _context.SaveChanges();

            return Ok(pedidoObj);
        }

        [HttpDelete("{Id}")]
        public ActionResult DeletePedido(int Id)
        {
            var pedidoObj = _context.Pedidos.FirstOrDefault(p => p.Id == Id);

            if (pedidoObj == null)
                return NotFound("Pedido no encontrado");

            _context.Pedidos.Remove(pedidoObj);
            _context.SaveChanges();

            return NoContent();

        }
    }
}