using AD_D_Summit_BackEnd.Models;
using AD_D_Summit_BackEnd.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace AD_D_Summit_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MindfulnessController : ControllerBase
    {
        private readonly IMindfulnessService _service;
        private readonly IConfiguration _config;

        public MindfulnessController(IMindfulnessService service, IConfiguration config)
        {
            _service = service;
            _config = config;
        }
        // GET: api/<MindfulnessController1>
        [HttpGet("getAll")]
        public async Task<ActionResult<IEnumerable<Mindfulness>>> GetAll()
        {
            var mindfulnessResult = await _service.GetAllAsync();
            if (!mindfulnessResult.Success)
            {
                return BadRequest(new { Message = mindfulnessResult.Message, StatusCode = 400 });
            }
            return Ok(new { mindfulnessResult.Success, mindfulnessResult.Message, mindfulnessResult.MindfulnessAcitivity });
        }


    }
}
