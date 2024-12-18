using DevelopmentPatterns.Server.Models;

namespace DevelopmentPatterns.Server.Repositories.Interfaces
{
    public interface INamesRepository
    {
        Task<IEnumerable<Name>> GetNamesList();
        Task<Name?> GetNameById(int id);
        Task<Name> AddName(Name entity);
        void UpdateName(Name entity);
        void DeleteName(Name entity);
    }
}
