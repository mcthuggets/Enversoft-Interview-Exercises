using Enversoft_MiniProject.Models.DTOs;

namespace Enversoft_MiniProject.Services;

public interface ISupplierService
{
    Task<SupplierDto> AddSupplierAsync(CreateSupplierDto createSupplierDto);
    Task<IEnumerable<SupplierDto>> SearchSuppliersByNameAsync(string name);
}
