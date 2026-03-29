
using ProIdentity.Application.DTOs.Document;

namespace ProIdentity.Application.Interfaces.Services
{
    public interface IDocumentService
    {
        Task Upload(UploadDocumentDto dto);
    }
}
