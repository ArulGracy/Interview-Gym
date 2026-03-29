
using ProIdentity.Application.DTOs.Candidate;

namespace ProIdentity.Application.Interfaces.Services
{
    public interface ICandidateService
    {
        Task<IEnumerable<CandidateResponseDto>> GetAll();

        Task<CandidateResponseDto> GetById(Guid id);

        Task Create(CreateCandidateDto dto);

        Task Update(Guid id, UpdateCandidateDto dto);

        Task Delete(Guid id);
    }
}
