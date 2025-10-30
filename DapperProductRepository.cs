using System.Data;
using Dapper;
namespace DapperDemo;

public class DapperProductRepository : IProductRepository
{
    private readonly IDbConnection _connection;

    public DapperProductRepository(IDbConnection connection)
    {
        _connection = connection;
    }
    
    public IEnumerable<Product> GetProducts()
    {
        return _connection.Query<Product>("SELECT * FROM products;");
    }

    public void InsertProduct(string name, double price, int categoryId)
    {
        _connection.Execute("INSERT INTO products (Name, Price, CategoryId) VALUES (@name, @price, @categoryId);", new {name, price, categoryId});
    }
}