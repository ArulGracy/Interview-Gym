using Microsoft.AspNetCore.Mvc;

namespace ProIdentity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        [HttpGet]
        public IActionResult Search(string query)
        {
            // Later integrate ElasticSearch
            return Ok(new { message = $"Searching for {query}" });
        }
    }
}
