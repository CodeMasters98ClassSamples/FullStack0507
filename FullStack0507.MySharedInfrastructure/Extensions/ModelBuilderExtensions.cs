using FullStack0507.MySharedDomain.Entities;
using FullStack0507.MySharedInfrastructure.Seeder;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;

namespace FullStack0507.MySharedInfrastructure.Extensions;

public static class ModelBuilderExtensions
{
    /// <summary>
    /// this method gathers all classes marked by [Entity] attribute and register it to db context
    /// </summary>
    /// <param name="modelBuilder">ef core model builder</param>
    /// <param name="assemblies">assemblies to search for entity type</param>
    /// <returns>ef core model builder</returns>
    public static ModelBuilder RegisterAllEntities(this ModelBuilder modelBuilder, params Assembly[] assemblies)
    {
        IEnumerable<Type> types = assemblies.SelectMany(a => a.GetExportedTypes())
            .Where(t =>
                t is { IsClass: true, IsAbstract: false, IsPublic: true } &&
                Attribute.IsDefined(t, typeof(EntityAttribute)));

        foreach (Type type in types)
            modelBuilder.Entity(type);

        return modelBuilder;
    }

    /// <summary>
    /// this method get every seeder class that implements IBaseSeeder interface
    /// get seed data from each class and add data to entity table in database
    /// </summary>
    /// <param name="modelBuilder">ef core model builder</param>
    /// <returns>ef core model builder</returns>
    public static ModelBuilder ApplyFilter(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // 2. Create the query filter
            var parameter = Expression.Parameter(entityType.ClrType);

            // EF.Property<bool>(post, "IsDeleted")
            var propertyMethodInfo = typeof(EF).GetMethod("Property").MakeGenericMethod(typeof(bool));
            var isDeletedProperty = Expression.Call(propertyMethodInfo, parameter, Expression.Constant("IsDeleted"));

            // EF.Property<bool>(post, "IsDeleted") == false
            BinaryExpression compareExpression = Expression.MakeBinary(ExpressionType.Equal, isDeletedProperty, Expression.Constant(false));

            // post => EF.Property<bool>(post, "IsDeleted") == false
            var lambda = Expression.Lambda(compareExpression, parameter);

            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
        }
        return modelBuilder;
    }

    /// <summary>
    /// this method get every seeder class that implements IBaseSeeder interface
    /// get seed data from each class and add data to entity table in database
    /// </summary>
    /// <param name="modelBuilder">ef core model builder</param>
    /// <param name="assemblies">assemblies to search for seeder type</param>
    /// <returns>ef core model builder</returns>
    public static ModelBuilder RegisterAllSeeders(this ModelBuilder modelBuilder, params Assembly[] assemblies)
    {
        IEnumerable<Type> seederTypes = assemblies
            .SelectMany(a => a.GetTypes())
            .Where(IsValidSeederType);

        foreach (Type? seederType in seederTypes)
        {
            object? seeder = Activator.CreateInstance(seederType);

            if (seeder is null)
                continue;

            modelBuilder
                .Entity(GetEntityType(seederType))
                .HasData(GetSeedData(seederType, seeder));
        }
        return modelBuilder;
    }

    private static bool IsValidSeederType(Type type)
        => type is { IsClass: true, IsAbstract: false, IsPublic: true } &&
           type.GetInterfaces()
               .Any(i =>
                   i.IsGenericType &&
               i.GetGenericTypeDefinition() == typeof(IBaseSeeder<>));


    private static IEnumerable<IEntity> GetSeedData(Type seederType, object seederInstance)
    {
        MethodInfo? seedDataMethod = seederType.GetMethod(nameof(IBaseSeeder<IEntity>.GetSeedData));
        return seedDataMethod?.Invoke(seederInstance, null) as IEnumerable<IEntity> ?? Enumerable.Empty<IEntity>();
    }

    private static Type GetEntityType(Type seederType)
        => seederType.GetInterfaces()
            .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IBaseSeeder<>))
            .GenericTypeArguments[0];
}

