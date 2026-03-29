using ProIdentity.Domain.Entities;

namespace ProIdentity.Application.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<Candidate> Candidates { get; }

        IRepository<Document> Documents { get; }

        Task<int> SaveChangesAsync();
    }
}
