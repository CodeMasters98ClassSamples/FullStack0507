using MediatR;

namespace FullStack0507.MyApplication.Usecases.Products.Commands.AddProduct;

public class AddProductCommand: IRequest<int> 
{
    public decimal price { get; set; }
    public string description { get; set; }
    public string name { get; set; }
    public string barcode { get; set; }
}
