using Microsoft.EntityFrameworkCore;
using PropostaService.Domain.Entities;
using PropostaService.Infra.Data.Configurations;

namespace PropostaService.Infra.Data.Contexts;

public class PropostaDbContext : DbContext
{
    public PropostaDbContext(DbContextOptions<PropostaDbContext> options) : base(options)
    {
    }

    public DbSet<Proposta> Propostas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new PropostaConfiguration());
    }
}

