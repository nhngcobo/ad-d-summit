using AD_D_Summit_BackEnd.Models;
using AD_D_Summit_BackEnd.Repositories;
using NuGet.Protocol.Core.Types;

namespace AD_D_Summit_BackEnd.Services
{
    public class SpeakerService : ISpeakerService
    {
        private ISpeakerRepository _repo;

        public SpeakerService(ISpeakerRepository repo)
        {
            _repo = repo;
        }

        public async Task<(bool Success, string Message, IEnumerable<Speaker>? Speakers)> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<(bool Success, string Message, Speaker? Speaker)> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<(bool Success, string Message)> UploadSpeakerAsync(SpeakerUploadRequest request, string? imageUrl)
        {
            return await _repo.AddSpeakerAsync(request, imageUrl);
        }

        public async Task<(bool Success, string Message)> UpdateSpeakerPhotoAsync(int id, string imageUrl)
        {
            return await _repo.UpdateSpeakerPhotoAsync(id, imageUrl);
        }
    }
}
