using AD_D_Summit_BackEnd.Models;
using AD_D_Summit_BackEnd.Repositories;

namespace AD_D_Summit_BackEnd.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _repo;

        public EventService(IEventRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Event>> GetAllEventsAsync()
        {
            return await _repo.GetAllEventsAsync();
        }

        public async Task<Event?> GetEventByIdAsync(int id)
        {
            return await _repo.GetEventByIdAsync(id);
        }

        public async Task<(bool Success, string Message)> CreateEventAsync(Event newEvent)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(newEvent.Title))
                return (false, "Event title is required.");

            if (newEvent.StartTime >= newEvent.EndTime)
                return (false, "Start time must be before end time.");

            return (false, "Create functionality not implemented yet.");
        }
    }
}
