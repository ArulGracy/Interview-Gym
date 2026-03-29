using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProIdentity.Application.DTOs.Document;
using ProIdentity.Application.Interfaces.Services;

namespace ProIdentity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentService _service;

        public DocumentController(IDocumentService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(UploadDocumentDto dto)
        {
            await _service.Upload(dto);
            return Ok("Uploaded");
        }
    }
}
