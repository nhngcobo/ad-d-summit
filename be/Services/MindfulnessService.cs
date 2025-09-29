using AD_D_Summit_BackEnd.Models;
using AD_D_Summit_BackEnd.Repositories;

namespace AD_D_Summit_BackEnd.Services
{
    public class MindfulnessService : IMindfulnessService
    {
        private IMindfulnessRepository _repo;

        public MindfulnessService(IMindfulnessRepository repo)
        {
            _repo = repo;
        }

        public Task<(bool Success, string Message, IEnumerable<Mindfulness>? MindfulnessAcitivity)> GetAllAsync()
        {
            return _repo.GetAllAsync();
            throw new NotImplementedException();
        }
    }
}
