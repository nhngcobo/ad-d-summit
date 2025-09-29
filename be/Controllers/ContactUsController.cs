using AD_D_Summit_BackEnd.Models;
using AD_D_Summit_BackEnd.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AD_D_Summit_BackEnd.Controllers
{
    [Route("api/contactUs")]
    [ApiController]
    public class ContactUsController : ControllerBase
    {
        private readonly IContactUsService _service;
        private readonly IConfiguration _config;

        public ContactUsController(IContactUsService service, IConfiguration config)
        {
            _service = service;
            _config = config;
        }

        // POST: ContactUsController/Create
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ContactUs request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.CreateContactUsRequest(request);

            if (result.Success)
            {
                return Ok(new { result.Message, request.Email, StatusCode = 200 });
            }
            else
            {
                return BadRequest(new { result.Message, StatusCode = 400 });
            }
        }

    }
}
