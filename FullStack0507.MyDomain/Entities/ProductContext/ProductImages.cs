using FullStack0507.MySharedDomain.Entities;

namespace FullStack0507.MyDomain.Entities.ProductContext;

[Entity]
public class ProductImages
{
    public int Id { get; set; }
    public string ObjectStorageUrl { get; set; }
    public bool IsMain { get; set; }
    public DateTime UploadedAt { get; set; }

    public Product Product { get; set; }
}
