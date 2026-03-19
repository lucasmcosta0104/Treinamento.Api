using Microsoft.EntityFrameworkCore;
using Treinamento.Domain.Entities;

namespace Treinamento.Infrastructure
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Carro> Carro { get; set; }
    }
}
