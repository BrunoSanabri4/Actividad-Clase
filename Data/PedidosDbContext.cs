using Microsoft.EntityFrameworkCore;
using Proyecto_api.Models;

namespace Proyecto_api.Data
{
    public class PedidosDbContext:DbContext
    {
        public PedidosDbContext(DbContextOptions<PedidosDbContext> options) : base(options) { }

        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }




    }
}
