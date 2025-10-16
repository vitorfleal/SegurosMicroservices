using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Domain.ValueObjects;

namespace ContratacaoService.Infra.Data.Configurations;

public class ContratacaoConfiguration : IEntityTypeConfiguration<Contratacao>
{
    public void Configure(EntityTypeBuilder<Contratacao> builder)
    {
        builder.ToTable("Contratacoes");
        
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.PropostaId)
            .IsRequired();

        builder.Property(c => c.NumeroContrato)
            .HasConversion(
                v => v.Valor,
                v => NumeroContrato.Criar(v))
            .IsRequired()
            .HasMaxLength(50);

        builder.OwnsOne(c => c.Cliente, cliente =>
        {
            cliente.Property(cl => cl.Nome)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("ClienteNome");

            cliente.OwnsOne(cl => cl.Cpf, cpf =>
            {
                cpf.Property(cp => cp.Valor)
                    .IsRequired()
                    .HasMaxLength(11)
                    .HasColumnName("ClienteCpf");
            });
        });

        builder.OwnsOne(c => c.TipoSeguro, tipo =>
        {
            tipo.Property(t => t.Valor)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("TipoSeguro");
        });

        builder.OwnsOne(c => c.ValorPremio, valor =>
        {
            valor.Property(v => v.Valor)
                .HasColumnType("decimal(18,2)")
                .IsRequired()
                .HasColumnName("ValorPremio");
        });

        builder.Property(c => c.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(c => c.DataContratacao)
            .IsRequired();

        builder.HasIndex(c => c.PropostaId).IsUnique();
        builder.HasIndex(c => c.NumeroContrato).IsUnique();
    }
}
