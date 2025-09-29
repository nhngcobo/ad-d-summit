using AD_D_Summit_BackEnd.Models;

namespace AD_D_Summit_BackEnd.Repositories
{
    public interface IMindfulnessRepository
    {

        Task<(bool Success, string Message, IEnumerable<Mindfulness>? mindfulnessesActivities)> GetAllAsync();
    }
}
