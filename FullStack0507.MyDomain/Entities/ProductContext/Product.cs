using FullStack0507.MyDomain.ValueObjects;
using FullStack0507.MySharedDomain.Entities;
using System.ComponentModel.DataAnnotations;

namespace FullStack0507.MyDomain.Entities.ProductContext;

/// <summary>
/// Modeling
/// Class -> Properties , Methods
/// </summary>
/// [Entity]
/// 
[Entity]
public class Product : IEntity, IDeletableEntity, IUpdatableEntity
{
    /// <summary>
    /// Required by EF Core, which materializes the entity with any state (including a soft deleted
    /// one) and needs a parameterless constructor for it.
    /// Business callers must always go through <see cref="Add"/>.
    /// </summary>
    internal Product()
    {
    }

    public int Id { get; private set; }

    public string Name { get;  private set; }
    public string Description { get; private set; }
    public Price Price { get; private set; }
    public string Barcode { get; private set; }
    public long Quantity { get; private set; }
    public DateTime ExpireAt { get; private set; }
    public List<ProductImages> Images { get; set; }
    public List<ProductAttributes> Attributes { get; set; }
    public AddByType AddBytype { get; private set; }
    public DateTime CreatedAt { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public DateTime? UpdatedAt { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public int UpdatedByUserId { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }

    public void Update(string name, string description, decimal price, string barcode)
    {
        if (string.IsNullOrEmpty(name) || name.Length <= 2)
            throw new Exception("لطفا نام محصول را به صورت صحیح وارد نمایید.");

        if (string.IsNullOrEmpty(description) || description.Length <= 2)
            throw new Exception("لطفا توضیحات محصول را به صورت صحیح وارد نمایید.");

        if (string.IsNullOrEmpty(barcode))
            throw new Exception("لطفا بارکد را به صورت صحیح وارد نمایید.");

        Price = Price.Create(price); //price invariant -> value object

        Name = name;
        Description = description;
        Barcode = barcode;
    }

    public static Product Add(string name, string description, decimal price, string barcode)
    {
        if (string.IsNullOrEmpty(name) || name.Length <= 2)
            throw new Exception("لطفا نام محصول را به صورت صحیح وارد نمایید.");

        if (string.IsNullOrEmpty(barcode))
            throw new Exception("لطفا بارکد را به صورت صحیح وارد نمایید.");

        if (string.IsNullOrEmpty(description) || description.Length <= 2)
            throw new Exception("لطفا توضیحات محصول را به صورت صحیح وارد نمایید.");

        if (!barcode.StartsWith("TRE"))
        {
            throw new Exception("لطفا بارکد را به صورت صحیح وارد نمایید.");
        }

        return new Product
        {
            Name = name,
            Description = description,
            Price = Price.Create(price), //price invariant -> value object
            Barcode = barcode
        };
    }

    /// <summary>
    /// Soft delete: the row is kept (history, order details, ...) and only flagged as deleted.
    /// Idempotent, so a second call keeps the first deletion date.
    /// </summary>
    public void Delete(DateTime? deletedAt = null)
    {
        if (IsDeleted)
            return;

        IsDeleted = true;
        DeletedAt = deletedAt ?? DateTime.UtcNow;
    }

    /// <summary>
    /// Reverts <see cref="Delete"/>; used by restore scenarios.
    /// </summary>
    public void Restore()
    {
        if (!IsDeleted)
            return;

        IsDeleted = false;
        DeletedAt = null;
    }
}
