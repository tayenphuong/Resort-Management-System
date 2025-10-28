using LuxuryResort.Models;
using LuxuryResort.Data;
using Microsoft.EntityFrameworkCore;
namespace LuxuryResort.Services

{
    public class MaterialService : IMaterialService
    {
        private readonly LuxuryResortContext _context;

        public MaterialService(LuxuryResortContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Material>> GetAllAsync()
            => await _context.Materials.ToListAsync();

        public async Task<Material> GetByIdAsync(int id)
            => await _context.Materials.FindAsync(id);

        public async Task AddAsync(Material material)
        {
            _context.Materials.Add(material);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Material material)
        {
            _context.Materials.Update(material);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var material = await GetByIdAsync(id);
            if (material != null)
            {
                _context.Materials.Remove(material);
                await _context.SaveChangesAsync();
            }
        }
    }
}
