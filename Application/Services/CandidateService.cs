
using AutoMapper;
using ProIdentity.Application.DTOs.Candidate;
using ProIdentity.Application.Exceptions;
using ProIdentity.Application.Interfaces;
using ProIdentity.Application.Interfaces.Services;
using ProIdentity.Domain.Entities;

namespace ProIdentity.Application.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;

        public CandidateService(IUnitOfWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CandidateResponseDto>> GetAll()
        {
            var data = await _unit.Candidates.GetAllAsync();
            return _mapper.Map<IEnumerable<CandidateResponseDto>>(data);
        }

        public async Task<CandidateResponseDto> GetById(Guid id)
        {
            var candidate = await _unit.Candidates.GetByIdAsync(id);

            if (candidate == null)
                throw new CustomException("Candidate not found");

            return _mapper.Map<CandidateResponseDto>(candidate);
        }

        public async Task Create(CreateCandidateDto dto)
        {
            var entity = _mapper.Map<Candidate>(dto);

            await _unit.Candidates.AddAsync(entity);
            await _unit.SaveChangesAsync();
        }

        public async Task Update(Guid id, UpdateCandidateDto dto)
        {
            var candidate = await _unit.Candidates.GetByIdAsync(id);

            if (candidate == null)
                throw new CustomException("Candidate not found");

            _mapper.Map(dto, candidate);

            _unit.Candidates.Update(candidate);
            await _unit.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var candidate = await _unit.Candidates.GetByIdAsync(id);

            if (candidate == null)
                throw new CustomException("Candidate not found");

            _unit.Candidates.Remove(candidate);
            await _unit.SaveChangesAsync();
        }
    }
}
