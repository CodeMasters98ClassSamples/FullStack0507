using FullStack0507.MyApplication.Contracts;
using FullStack0507.MyDomain.Entities.ProductContext;
using FullStack0507.MyInfrastructure.Persistence.Consts;
using FullStack0507.MySharedApplication.Wrappers;
using FullStack0507.MySharedInfrastructure.Extensions;
using FullStack0507.MySharedInfrastructure.Seeder;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace FullStack0507.MyInfrastructure.Persistence.Contexts;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder
            .HasDefaultSchema(EntitySchema.Product)
            .RegisterAllEntities(typeof(FullStack0507.MyDomain.ConfigureLayer).Assembly)
            .RegisterAllSeeders(typeof(IBaseSeeder<>).Assembly)
            .ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly())
            ;
    }


    public DbSet<Product> Products { get; set; }

    public Task<Result> TrySaveChangesAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }


    Task IAppDbContext.SaveChangesAsync(CancellationToken ct)
    {
        return SaveChangesAsync(ct);
    }
}
