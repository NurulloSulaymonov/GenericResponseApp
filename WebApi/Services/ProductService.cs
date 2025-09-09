using System.Data;
using System.Net;
using Dapper;
using WebApi.Data;
using WebApi.Data.Enitites;
using WebApi.Response;
namespace WebApi.Services;

public class ProductService : IProductService
{
    private readonly IDbContext _dbContext;

    public ProductService(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public Response<IEnumerable<Product>> GetAll()
    {
        var sql = "SELECT * FROM Products";
        var response = _dbContext.GetConnection().Query<Product>(sql);
        return new Response<IEnumerable<Product>>(response);
    }

    public Response<Product?> GetById(int id)
    {
        var sql = "SELECT * FROM Products WHERE Id = @Id";
        var response = _dbContext.GetConnection().QueryFirstOrDefault<Product>(sql, new { Id = id });
        if (response != null)
            return new Response<Product?>(response);
        else return new Response<Product?>(HttpStatusCode.NotFound,"");

    }

    public Response<int> Create(Product product)
    {
        var sql = @"
            INSERT INTO Products (Name, Price, StockQuantity) 
            VALUES (@Name, @Price, @StockQuantity) 
            RETURNING Id";
       var response =  _dbContext.GetConnection().ExecuteScalar<int>(sql, product);
       return new Response<int>(response);
    }

    public Response<bool> Update(Product product)
    {
        var sql = @"
            UPDATE Products 
            SET Name = @Name, Price = @Price, StockQuantity = @StockQuantity 
            WHERE Id = @Id";
        var affected = _dbContext.GetConnection().Execute(sql, product);
        return new Response<bool>(affected>0);
    }

    public Response<bool> Delete(int id)
    {
        var sql = "DELETE FROM Products WHERE Id = @Id";
        var affected = _dbContext.GetConnection().Execute(sql, new { Id = id });
        return new Response<bool>(affected>0);
    }
}