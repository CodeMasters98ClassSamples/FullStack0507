using FullStack0507.MyDomain.Entities.ProductContext;
using Microsoft.EntityFrameworkCore;

namespace FullStack0507.MyInfrastructure.Persistence.Contexts;

/// <summary>
/// Read-only counterpart of <see cref="AppDbContext"/>: it reads the same database, but through a
/// read-only connection string (e.g. a login with only <c>db_datareader</c>, or a read replica),
/// so a reporting / query path can never write by accident.
/// The model configuration below must stay identical to <see cref="AppDbContext.OnModelCreating"/>,
/// otherwise both contexts would map the same tables differently.
/// </summary>
public class AppDbContextReadonly : DbContext
{
    public AppDbContextReadonly(DbContextOptions<AppDbContextReadonly> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    public override int SaveChanges()
        => throw ReadOnlyException();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
        => throw ReadOnlyException();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => throw ReadOnlyException();

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        => throw ReadOnlyException();

    //Config
    //Bind
    //Table
    //Seed
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(builder =>
        {
            //Value object -> owned type (same table, column named 'Price')
            builder.OwnsOne(product => product.Price, price =>
            {
                price.Property(p => p.Value)
                    .HasColumnName("Price")
                    .HasPrecision(18, 2)
                    .IsRequired();

                price.Property(p => p.Currency)
                    .HasColumnName("PriceCurrency")
                    .HasMaxLength(3)
                    .IsRequired();
            });
        });
    }

    private static InvalidOperationException ReadOnlyException()
        => new($"{nameof(AppDbContextReadonly)} is read-only; use {nameof(AppDbContext)} to write.");
}
