using AD_D_Summit_BackEnd.Models;

namespace AD_D_Summit_BackEnd.Services
{
    public interface IEventService
    {
        Task<IEnumerable<Event>> GetAllEventsAsync();
        Task<Event?> GetEventByIdAsync(int id);
        Task<(bool Success, string Message)> CreateEventAsync(Event newEvent);
    }
}
