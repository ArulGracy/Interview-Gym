using AutoMapper;
using ProIdentity.Application.DTOs.Candidate;
using ProIdentity.Domain.Entities;

namespace ProIdentity.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateCandidateDto, Candidate>();

            CreateMap<UpdateCandidateDto, Candidate>();

            CreateMap<Candidate, CandidateResponseDto>();
        }
    }
}
