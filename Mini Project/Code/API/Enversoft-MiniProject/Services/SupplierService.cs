using Enversoft_MiniProject.Helpers;
using Enversoft_MiniProject.Models;
using Enversoft_MiniProject.Models.DTOs;
using Enversoft_MiniProject.Repositories;

namespace Enversoft_MiniProject.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _repository;

    public SupplierService(ISupplierRepository repository)
    {
        _repository = repository;
    }

    public async Task<SupplierDto> AddSupplierAsync(CreateSupplierDto createSupplierDto)
    {
        var supplier = new Supplier
        {
            Code = createSupplierDto.Code,
            Name = createSupplierDto.Name,
            Telephone = PhoneNumberHelper.RemoveSpaces(createSupplierDto.Telephone)
        };

        var addedSupplier = await _repository.AddAsync(supplier);

        return new SupplierDto
        {
            Code = addedSupplier.Code,
            Name = addedSupplier.Name,
            Telephone = addedSupplier.Telephone,
            PhoneType = PhoneNumberHelper.ClassifyPhoneType(addedSupplier.Telephone)
        };
    }

    public async Task<IEnumerable<SupplierDto>> SearchSuppliersByNameAsync(string name)
    {
        var suppliers = await _repository.SearchByNameAsync(name);

        return suppliers.Select(s => new SupplierDto
        {
            Code = s.Code,
            Name = s.Name,
            Telephone = s.Telephone,
            PhoneType = PhoneNumberHelper.ClassifyPhoneType(s.Telephone)
        });
    }
}
