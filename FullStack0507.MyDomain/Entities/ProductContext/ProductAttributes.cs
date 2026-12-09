using FullStack0507.MySharedDomain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FullStack0507.MyDomain.Entities.ProductContext;

[Entity]
public class ProductAttributes
{
    public int Id { get; set; }
    public string Key { get; set; }
    public string Value { get; set; }
    public DateTime CreatedAt { get; set; }

    public Product Product { get; set; }
}
