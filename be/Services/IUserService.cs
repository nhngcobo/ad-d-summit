using AD_D_Summit_BackEnd.Models;

namespace AD_D_Summit_BackEnd.Services
{
    public interface IUserService
    {
        Task<(bool Success, string Message)> RegisterUserAsync(RegistrationRequest request);
        Task<(bool Success, string Message)> ConfirmAttendanceAsync(ConfirmAttendanceRequest request);
        Task<(bool Success, string Message)> ConfirmTravelAsync(ConfirmTravelRequest request);
        Task<(bool Success, string Message)> UserLogin(LoginRequest request);
#if !V1_RELEASE
        Task<(bool Success, string Message, UserProfileResponse? Profile)> UserProfile(UserProfileRequest request);
        Task<(bool Success, string Message)> UpdateUserProfileAsync(UpdateProfileRequest request);
        
#endif
        Task<(bool Success, string Message, int Count)> GetConfirmedAttendeeCountAsync();

    }

}
