using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infra.Data.Context;

public class ContractContext : DbContext
{
    public ContractContext(DbContextOptions<ContractContext> options) : base(options)
    {
    }

    public DbSet<Contract> Contracts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contract>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ProposalId).IsRequired();
            entity.Property(e => e.ContractDate).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();

            entity.HasIndex(e => e.ProposalId).IsUnique();
        });

        base.OnModelCreating(modelBuilder);
    }
}
