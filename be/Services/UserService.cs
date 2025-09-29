using AD_D_Summit_BackEnd.Models;
using AD_D_Summit_BackEnd.Repositories;


namespace AD_D_Summit_BackEnd.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }
 
        public async Task<(bool Success, string Message)> RegisterUserAsync(RegistrationRequest request)
        {
            if (await _repo.UserExistsAsync(request.Email))
                return (false, "Email already registered");

            var success = await _repo.RegisterUserAsync(request);
            return success
                ? (true, "Registration successful")
                : (false, "Failed to register user");
        }

        public async Task<(bool Success, string Message)> UserLogin(LoginRequest request)
        {
            var success = await _repo.UserLogin(request);
            return success
                ? (true, "Login successful")
                : (false, "Invalid email or password");
        }
#if !V1_RELEASE

        public async Task<(bool Success, string Message, UserProfileResponse? Profile)> UserProfile(UserProfileRequest request)
        {
            return await _repo.UserProfile(request);
        }

        public async Task<(bool Success, string Message)> UpdateUserProfileAsync(UpdateProfileRequest request)
        {
            return await _repo.UpdateUserProfileAsync(request);
        }
#endif
        public async Task<(bool Success, string Message)> ConfirmAttendanceAsync(ConfirmAttendanceRequest request)
        {
            return await _repo.ConfirmAttendanceAsync(request);
        }

        public async Task<(bool Success, string Message)> ConfirmTravelAsync(ConfirmTravelRequest request)
        {
            return await _repo.ConfirmTravelAsync(request);
        }

        public async Task<(bool Success, string Message, int Count)> GetConfirmedAttendeeCountAsync()
        {
            return await _repo.GetConfirmedAttendeeCountAsync();
        }
    }
}
