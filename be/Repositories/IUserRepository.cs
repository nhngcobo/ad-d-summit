using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using AD_D_Summit_BackEnd.Models;
using Microsoft.AspNetCore.Identity.Data;
using LoginRequest = AD_D_Summit_BackEnd.Models.LoginRequest;

namespace AD_D_Summit_BackEnd.Repositories
{
    public interface IUserRepository
    {
        Task<bool> RegisterUserAsync(RegistrationRequest request);

        Task<bool> UserExistsAsync(string email);
        Task<bool> UserLogin(LoginRequest request);
#if !V1_RELEASE

        Task<(bool Success, string Message, UserProfileResponse? Profile)> UserProfile(UserProfileRequest request);
        Task<(bool Success, string Message)> UpdateUserProfileAsync(UpdateProfileRequest request);

#endif
        Task<(bool Success, string Message)> ConfirmAttendanceAsync(ConfirmAttendanceRequest request);
        Task<(bool Success, string Message)> ConfirmTravelAsync(ConfirmTravelRequest request);
        Task<(bool Success, string Message, int Count)> GetConfirmedAttendeeCountAsync();

    }
}
