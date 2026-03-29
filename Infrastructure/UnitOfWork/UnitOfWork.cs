using ProIdentity.Application.Interfaces;
using ProIdentity.Domain.Entities;
using ProIdentity.Infrastructure.Data;
using ProIdentity.Infrastructure.Repositories;

namespace ProIdentity.Infrastructure.UnitOfWork
{
    public class UnitOfWorks : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IRepository<Candidate> Candidates { get; }
        public IRepository<Document> Documents { get; }

        public UnitOfWorks(AppDbContext context)
        {
            _context = context;

            Candidates = new Repository<Candidate>(_context);
            Documents = new Repository<Document>(_context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
