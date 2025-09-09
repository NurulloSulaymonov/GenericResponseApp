using WebApi.Data.Enitites;
using WebApi.Response;

namespace WebApi.Services;

public interface IProductService
{
    Response<IEnumerable<Product>> GetAll();
    Response<Product?> GetById(int id);
    Response<int> Create(Product product);
    Response<bool> Update(Product product);
    Response<bool> Delete(int id);
}