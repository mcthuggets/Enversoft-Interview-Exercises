using Enversoft_MiniProject.Data;
using Enversoft_MiniProject.Models;
using Microsoft.EntityFrameworkCore;

namespace Enversoft_MiniProject.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly ApplicationDbContext _context;

    public SupplierRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Supplier> AddAsync(Supplier supplier)
    {
        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task<IEnumerable<Supplier>> SearchByNameAsync(string name)
    {
        return await _context.Suppliers
            .Where(s => s.Name.Contains(name))
            .ToListAsync();
    }
}
