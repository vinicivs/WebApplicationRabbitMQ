using Microsoft.EntityFrameworkCore;
using WebApplicationRabbitMQ.Models;

namespace WebApplicationRabbitMQ.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }
            public DbSet<Cep> Cep { get; set; }
    }

}
