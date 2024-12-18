using DevelopmentPatterns.Server.Repositories.Interfaces;

namespace DevelopmentPatterns.Server.UnitOfWork.Interface
{
    public interface IUnitOfWork
    {
        INamesRepository NamesRepository { get; }
        Task<int> Save();
    }
}
