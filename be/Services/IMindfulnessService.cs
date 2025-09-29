using AD_D_Summit_BackEnd.Models;

namespace AD_D_Summit_BackEnd.Services
{
    public interface IMindfulnessService
    {

        public Task<(bool Success, string Message, IEnumerable<Mindfulness>? MindfulnessAcitivity)> GetAllAsync();
    }
}
