using AD_D_Summit_BackEnd.Models;

namespace AD_D_Summit_BackEnd.Repositories
{
    public interface IBreakoutRoomRepository
    {
        Task<IEnumerable<BreakoutRoom>> GetAllBreakoutRoomsAsync();
        Task<IEnumerable<BreakoutRoom>> GetBreakoutRoomsByEventIdAsync(int eventId);

    }
}
