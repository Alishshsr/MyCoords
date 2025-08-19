using alis.Application.Services;
using alis.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace alis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoordsController : ControllerBase
    {
        private readonly CoordsService _coordsService;

        public CoordsController(CoordsService coordsService)
        {
            _coordsService = coordsService;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CoordsDto dto)
        {
            var result = await _coordsService.AddAsync(dto);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _coordsService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("bbox")]
        public async Task<IActionResult> GetInBoundingBox(
            double minLat, double minLon, double maxLat, double maxLon)
        {
            var result = await _coordsService.GetInBoundingBoxAsync(minLat, minLon, maxLat, maxLon);
            return Ok(result);
        }

        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportExcel([FromForm] ExcelUploadDto dto)
        {
            if (dto.File == null || dto.File.Length == 0)
                return BadRequest("Файл не выбран");

            using var stream = dto.File.OpenReadStream();
            var importedCount = await _coordsService.ImportExcelAsync(stream);

            return Ok(new { imported = importedCount });
        }
    }
}