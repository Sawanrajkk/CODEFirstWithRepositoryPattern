using WebAPIRepo.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;

namespace WebAPIRepo.Repos
{
    public interface ICustomerRepo
    {
        Task<IEnumerable<Customer>> GetAll();
        Task<Customer>GetById(int id);
        Task Add(Customer customer);
        Task Update(Customer customer);
        Task DeleteById(int id);
    }
}

