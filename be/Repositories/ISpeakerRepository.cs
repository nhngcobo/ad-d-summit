using AD_D_Summit_BackEnd.Models;

namespace AD_D_Summit_BackEnd.Repositories
{
    public interface ISpeakerRepository
    {

        Task<(bool Success, string Message, IEnumerable<Speaker>? Speakers)> GetAllAsync();
        Task<(bool Success, string Message, Speaker? Speaker)> GetByIdAsync(int id);
    Task<(bool Success, string Message)> AddSpeakerAsync(SpeakerUploadRequest request, string? imageUrl);
    Task<(bool Success, string Message)> UpdateSpeakerPhotoAsync(int id, string imageUrl);

    }
}
