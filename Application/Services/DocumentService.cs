
using ProIdentity.Application.DTOs.Document;
using ProIdentity.Application.Interfaces;
using ProIdentity.Application.Interfaces.Services;
using ProIdentity.Domain.Entities;

namespace ProIdentity.Application.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IUnitOfWork _unit;

        public DocumentService(IUnitOfWork unit)
        {
            _unit = unit;
        }

        public async Task Upload(UploadDocumentDto dto)
        {
            var doc = new Document
            {
                FileName = dto.FileName,
                FilePath = dto.FilePath,
                DocumentType = dto.DocumentType,
                CandidateId = dto.CandidateId
            };

            await _unit.Documents.AddAsync(doc);
            await _unit.SaveChangesAsync();
        }
    }
}
