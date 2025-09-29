        // POST: api/Speaker/{id}/upload-photo
        
using AD_D_Summit_BackEnd.Models;
using AD_D_Summit_BackEnd.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AD_D_Summit_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpeakerController : ControllerBase
    {
        private readonly ISpeakerService _service;
        private readonly IConfiguration _config;

        public SpeakerController(ISpeakerService service, IConfiguration config)
        {
            _service = service;
            _config = config;
        }

        // GET: api/Speaker/speaker/getAll
        [HttpGet("getAll")]
        public async Task<ActionResult<IEnumerable<Speaker>>> GetAll()
        {
            var speakersResults = await _service.GetAllAsync();
            if (!speakersResults.Success)
            {
                return BadRequest(new { Message = speakersResults.Message, StatusCode = 400 });
            }
            return Ok(new { speakersResults.Success, speakersResults.Message, speakersResults.Speakers });
        }

        // GET: api/Speaker/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Speaker>> Get(int id)
        {
            var speaker = await _service.GetByIdAsync(id);
            if (!speaker.Success)
            {
                return NotFound(new { Message = speaker.Message, StatusCode = 404 });
            }
            return Ok(new { speaker.Success, speaker.Message, speaker.Speaker });
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadSpeaker([FromForm] SpeakerUploadRequest request, IFormFile? image)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string? imageUrl = null;

            if (image != null && image.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                imageUrl = $"/uploads/{uniqueFileName}";
            }

            var result = await _service.UploadSpeakerAsync(request, imageUrl);

            return result.Success
                ? Ok(new { message = result.Message, statusCode = 200 })
                : BadRequest(new { message = result.Message, statusCode = 400 });
        }

        [HttpPost("{id}/upload-photo")]
        public async Task<IActionResult> UploadSpeakerPhoto(int id, IFormFile image)
        {
            if (image == null || image.Length == 0)
                return BadRequest(new { message = "No image file provided.", statusCode = 400 });

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            var imageUrl = $"/uploads/{uniqueFileName}";

            var result = await _service.UpdateSpeakerPhotoAsync(id, imageUrl);

            return result.Success
                ? Ok(new { message = result.Message, statusCode = 200, imageUrl })
                : BadRequest(new { message = result.Message, statusCode = 400 });
        }
    }
}
