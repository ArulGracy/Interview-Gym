using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProIdentity.Application.DTOs.Candidate;
using ProIdentity.Application.Interfaces.Services;

namespace ProIdentity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CandidateController : ControllerBase
    {
        private readonly ICandidateService _service;

        public CandidateController(ICandidateService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            return Ok(await _service.GetById(id));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreateCandidateDto dto)
        {
            await _service.Create(dto);
            return Ok("Created");
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateCandidateDto dto)
        {
            await _service.Update(id, dto);
            return Ok("Updated");
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.Delete(id);
            return Ok("Deleted");
        }
    }
}
