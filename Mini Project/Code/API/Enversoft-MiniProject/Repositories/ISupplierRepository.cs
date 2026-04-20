using Enversoft_MiniProject.Models;

namespace Enversoft_MiniProject.Repositories;

public interface ISupplierRepository
{
    Task<Supplier> AddAsync(Supplier supplier);
    Task<IEnumerable<Supplier>> SearchByNameAsync(string name);
}
