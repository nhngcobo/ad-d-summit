using AD_D_Summit_BackEnd.Models;

namespace AD_D_Summit_BackEnd.Services
{
    public interface IBreakoutRoomService
    {
        Task<IEnumerable<BreakoutRoom>> RetrieveAllBreakoutRoomsAsync();
        Task<IEnumerable<BreakoutRoom>> RetrieveBreakoutRoomsForEventAsync(int eventId);

    }
}
