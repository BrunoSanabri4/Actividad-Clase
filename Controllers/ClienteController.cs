using Microsoft.AspNetCore.Mvc;
using Proyecto_api.Data;
using Proyecto_api.Models;

namespace Proyecto_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly PedidosDbContext _context;

        public ClienteController(PedidosDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult GetClientes()
        {
            return Ok(_context.Clientes.ToList());
        }

        [HttpGet("{id}")]
        public ActionResult<Cliente> GetCliente(int id)
        {
            var cliente = _context.Clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
                return NoContent();

            return Ok(cliente);
        }

        [HttpPost]
        public ActionResult CreateCliente(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nombre))
                return BadRequest("El nombre es obligatorio");
            if (cliente.Telefono <= 0)
                return BadRequest("El telefono es obligatorio");
            if (string.IsNullOrWhiteSpace(cliente.Direccion))
                return BadRequest("La direccion es obligatoria");
            if (string.IsNullOrWhiteSpace(cliente.Correo))
                return BadRequest("El correo es obligatorio");

            _context.Clientes.Add(cliente);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetCliente), new { id = cliente.Id }, cliente);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateCliente(int id, Cliente cliente)
        {
            var clienteObj = _context.Clientes.FirstOrDefault(c => c.Id == id);

            if (clienteObj == null)
                return NotFound("Cliente no encontrado");

            if (string.IsNullOrWhiteSpace(cliente.Nombre))
                return BadRequest("El nombre es obligatorio");
            if (cliente.Telefono <= 0)
                return BadRequest("El telefono es obligatorio");
            if (string.IsNullOrWhiteSpace(cliente.Direccion))
                return BadRequest("La direccion es obligatoria");
            if (string.IsNullOrWhiteSpace(cliente.Correo))
                return BadRequest("El correo es obligatorio");

            clienteObj.Nombre = cliente.Nombre;
            clienteObj.Telefono = cliente.Telefono;
            clienteObj.Direccion = cliente.Direccion;
            clienteObj.Correo = cliente.Correo;
            clienteObj.Activo = cliente.Activo;

            _context.SaveChanges();

            return Ok(clienteObj);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteCliente(int id)
        {
            var clienteObj = _context.Clientes.FirstOrDefault(c => c.Id == id);

            if (clienteObj == null)
                return NotFound("Cliente no encontrado");

            _context.Clientes.Remove(clienteObj);
            _context.SaveChanges();

            return NoContent();
        }

        [HttpGet("buscar")]
        public ActionResult<IEnumerable<Cliente>> BuscarCliente(string? nombre, bool? activo)
        {
            var cliente = _context.Clientes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                cliente = cliente.Where(c => c.Nombre.Contains(nombre));
            }

            if (activo.HasValue)
            {
                cliente = cliente.Where(c => c.Activo == activo.Value);
            }

            var resultado = cliente.ToList();

            if (!resultado.Any())
                return NoContent();

            return Ok(resultado);
        }
    }
}