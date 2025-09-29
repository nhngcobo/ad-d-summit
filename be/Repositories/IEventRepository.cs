using AD_D_Summit_BackEnd.Models;

namespace AD_D_Summit_BackEnd.Repositories
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> GetAllEventsAsync();
        Task<Event?> GetEventByIdAsync(int id);
    }
}
