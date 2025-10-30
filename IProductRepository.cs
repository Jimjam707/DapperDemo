namespace DapperDemo;

public interface IProductRepository
{
    IEnumerable<Product> GetProducts();

    void InsertProduct(string name, double price, int categoryId);
}

