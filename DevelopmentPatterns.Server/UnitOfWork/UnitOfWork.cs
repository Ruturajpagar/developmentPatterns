using DevelopmentPatterns.Server.Data;
using DevelopmentPatterns.Server.Repositories;
using DevelopmentPatterns.Server.Repositories.Interfaces;
using DevelopmentPatterns.Server.UnitOfWork.Interface;

namespace DevelopmentPatterns.Server.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDbContext _context;
        public INamesRepository NamesRepository { get; private set; }

        public UnitOfWork (ApplicationDbContext context)
        {
            _context = context;
            NamesRepository = new NamesRepository(_context);
        }

        public async Task<int> Save ()
        {
            var changedRows = await _context.SaveChangesAsync();
            return changedRows;
        }
    }
}
