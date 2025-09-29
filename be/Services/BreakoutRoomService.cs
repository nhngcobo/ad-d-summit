using AD_D_Summit_BackEnd.Models;
using AD_D_Summit_BackEnd.Repositories;

namespace AD_D_Summit_BackEnd.Services
{
    public class BreakoutRoomService : IBreakoutRoomService
    {
        private readonly IBreakoutRoomRepository _repository;

        public BreakoutRoomService(IBreakoutRoomRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<BreakoutRoom>> RetrieveAllBreakoutRoomsAsync()
        {
            return await _repository.GetAllBreakoutRoomsAsync();
        }

        public async Task<IEnumerable<BreakoutRoom>> RetrieveBreakoutRoomsForEventAsync(int eventId)
        {
            return await _repository.GetBreakoutRoomsByEventIdAsync(eventId);
        }
    }
}
