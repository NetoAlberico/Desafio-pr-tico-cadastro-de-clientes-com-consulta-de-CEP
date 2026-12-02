using CadastroClientes.Application.Validation;
using CadastroClientes.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CadastroClientes.Infrastructure.Data.Configurations;

/// <summary>
/// Mapeamento da tabela Clientes. Deve ficar alinhado com database/schema.sql,
/// script usado para gerar o arquivo clientes.db versionado no repositório.
/// </summary>
public sealed class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> b)
    {
        b.ToTable("Clientes");
        b.HasKey(c => c.Id);
        b.Property(c => c.Id).ValueGeneratedOnAdd();

        b.Property(c => c.Nome).IsRequired().HasMaxLength(ClienteValidator.NomeMax);
        b.Property(c => c.Telefone).IsRequired().HasMaxLength(11);
        b.Property(c => c.Cep).IsRequired().HasMaxLength(8);
        b.Property(c => c.Logradouro).IsRequired().HasMaxLength(ClienteValidator.LogradouroMax);
        b.Property(c => c.Numero).IsRequired().HasMaxLength(ClienteValidator.NumeroMax);
        b.Property(c => c.Complemento).HasMaxLength(ClienteValidator.ComplementoMax);
        b.Property(c => c.Bairro).HasMaxLength(ClienteValidator.BairroMax);
        b.Property(c => c.Cidade).IsRequired().HasMaxLength(ClienteValidator.CidadeMax);
        b.Property(c => c.Uf).IsRequired().HasMaxLength(2);

        // SQLite não guarda o "Kind" do DateTime; gravamos em UTC e marcamos como UTC na leitura.
        b.Property(c => c.DataCadastro)
            .IsRequired()
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
    }
}
