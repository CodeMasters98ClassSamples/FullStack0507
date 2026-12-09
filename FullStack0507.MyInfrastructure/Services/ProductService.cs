using FullStack0507.MyApplication.Intefaces;
using FullStack0507.MyDomain.Entities.ProductContext;
using FullStack0507.MyInfrastructure.Persistence.Contexts;

namespace FullStack0507.MyInfrastructure.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _appDbContext;

    public ProductService(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public int Add(Product product)
    {
        //object
        //Work with Database

        //Sql Server
        _appDbContext.Set<Product>().Add(product);
        _appDbContext.SaveChanges();


        //Oracel

        return product.Id;
    }
    
    public bool Delete(int id)
    {
        var product = _appDbContext.Products.FirstOrDefault(x => x.Id == id);
        if (product is null)
            return false;

        return true;
    }

    public List<Product> GetAll(int id)
    {
        var products = _appDbContext.Products.ToList();
        return products;
    }

    public List<Product> GetAll()
    {
        var products = _appDbContext.Products.ToList();
        return products;
    }

    public Product? GetById(int id)
    {
        var product = _appDbContext.Products.FirstOrDefault(x => x.Id == id);
        return product;
    }

    public Product? GetByBarcode(string barcode)
    {
        var product = _appDbContext.Products.FirstOrDefault(x => x.Barcode == barcode);
        return product;
    }

    public Product GetProductById(int id)
    {
        var product = _appDbContext.Products.FirstOrDefault(x => x.Id == id);
        return product;
    }



    public bool Update(Product product)
    {
        var productFromDb = _appDbContext.Products.FirstOrDefault(x => x.Id == product.Id);
        if (productFromDb is null)
            return false;

        productFromDb.Update(product.Name, product.Description, product.Price, product.Barcode);
        _appDbContext.SaveChanges();

        return true;


    }
}
