using FullStack0507.MySharedDomain.Entities;

namespace FullStack0507.MyDomain.Entities.OrderContext.OrderAggregate;

[Entity]
public class OrderHistory
{
    public int Id { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
