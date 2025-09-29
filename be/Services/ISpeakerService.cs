
using AD_D_Summit_BackEnd.Models;

namespace AD_D_Summit_BackEnd.Services
{
    public interface ISpeakerService
    {
        public Task<(bool Success, string Message, IEnumerable<Speaker>? Speakers)> GetAllAsync();

        public Task<(bool Success, string Message, Speaker? Speaker)> GetByIdAsync(int id);
    Task<(bool Success, string Message)> UploadSpeakerAsync(SpeakerUploadRequest request, string? imageUrl);
    Task<(bool Success, string Message)> UpdateSpeakerPhotoAsync(int id, string imageUrl);
    }
}
