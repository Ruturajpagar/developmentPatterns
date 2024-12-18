using DevelopmentPatterns.Server.Data;
using DevelopmentPatterns.Server.Models;
using DevelopmentPatterns.Server.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DevelopmentPatterns.Server.Repositories
{
    public class NamesRepository : INamesRepository
    {
        private readonly ApplicationDbContext _context;

        public NamesRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Name>> GetNamesList ()
        {
            return await _context.Names.ToListAsync();
        }

        public async Task<Name?> GetNameById (int id)
        {
            return await _context.Names.FindAsync(id);
        }

        public async Task<Name> AddName (Name entity)
        {
            var result = await _context.Names.AddAsync(entity);

            return result.Entity;
        }

        public void UpdateName (Name entity)
        {
            _context.Names.Update(entity);
        }

        public void DeleteName (Name entity)
        {
            _context.Names.Remove(entity);
        }
    }
}
