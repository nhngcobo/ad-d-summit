using AD_D_Summit_BackEnd.Services;
using Microsoft.AspNetCore.Mvc;

namespace AD_D_Summit_BackEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BreakoutRoomController : ControllerBase
    {
        private readonly IBreakoutRoomService _service;

        public BreakoutRoomController(IBreakoutRoomService service)
        {
            _service = service;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllBreakoutRooms()
        {
            var rooms = await _service.RetrieveAllBreakoutRoomsAsync();
            return Ok(rooms);
        }

        [HttpGet]
        public async Task<IActionResult> GetBreakoutRoomsForEvent([FromQuery] int eventId)
        {
            var rooms = await _service.RetrieveBreakoutRoomsForEventAsync(eventId);
            return Ok(rooms);
        }
    }
}
