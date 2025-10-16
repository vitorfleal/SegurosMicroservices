using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropostaService.Domain.Entities;
using PropostaService.Domain.ValueObjects;

namespace PropostaService.Infra.Data.Configurations;

public class PropostaConfiguration : IEntityTypeConfiguration<Proposta>
{
    public void Configure(EntityTypeBuilder<Proposta> builder)
    {
        builder.ToTable("Propostas");
        
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.NumeroProposta)
            .HasConversion(
                v => v.Valor,
                v => NumeroProposta.Criar(v))
            .IsRequired()
            .HasMaxLength(50);

        builder.OwnsOne(p => p.Cliente, cliente =>
        {
            cliente.Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("ClienteNome");

            cliente.OwnsOne(c => c.Cpf, cpf =>
            {
                cpf.Property(c => c.Valor)
                    .IsRequired()
                    .HasMaxLength(11)
                    .HasColumnName("ClienteCpf");
            });
        });

        builder.OwnsOne(p => p.TipoSeguro, tipo =>
        {
            tipo.Property(t => t.Valor)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("TipoSeguro");
        });

        builder.OwnsOne(p => p.ValorPremio, valor =>
        {
            valor.Property(v => v.Valor)
                .HasColumnType("decimal(18,2)")
                .IsRequired()
                .HasColumnName("ValorPremio");
        });

        builder.Property(p => p.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(p => p.DataCriacao)
            .IsRequired();

        builder.Property(p => p.DataAtualizacao);

        builder.HasIndex(p => p.NumeroProposta).IsUnique();
    }
}

