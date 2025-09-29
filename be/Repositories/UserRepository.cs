using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using AD_D_Summit_BackEnd.Models;
using Microsoft.Data.SqlClient;
using Dapper;
using Microsoft.EntityFrameworkCore;

namespace AD_D_Summit_BackEnd.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IConfiguration _config;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(IConfiguration config, ILogger<UserRepository> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task<bool> RegisterUserAsync(RegistrationRequest request)
        {
            var sql = @"INSERT INTO Users (FirstName, LastName, Email, Region, Password, CellPhoneNumber)
                VALUES (@FirstName, @LastName, @Email, @Region, @Password, @CellPhoneNumber)";

            SqlConnection? conn = null;
            try
            {
                conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();

                var result = await conn.ExecuteAsync(sql, request);
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering user with email: {Email}", request.Email);
                return false;
            }
            finally
            {
                if (conn != null && conn.State != System.Data.ConnectionState.Closed)
                {
                    await conn.CloseAsync();
                }
            }
        }


        public async Task<bool> UserExistsAsync(string email)
        {
            var sql = "SELECT COUNT(1) FROM Users WHERE Email = @Email";
            SqlConnection? conn = null;
            try
            {
                conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();

                var count = await conn.ExecuteScalarAsync<int>(sql, new { Email = email });
                return count > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if user exists with email: {Email}", email);
                return false;
            }
            finally
            {
                if (conn != null && conn.State != System.Data.ConnectionState.Closed)
                {
                    await conn.CloseAsync();
                }
            }
        }

        public async Task<bool> UserLogin(LoginRequest request)
        {
            var sql = "SELECT COUNT(1) FROM Users WHERE Email = @Email AND Password = @Password";
            SqlConnection? conn = null;
            try
            {
                conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();

                var count = await conn.ExecuteScalarAsync<int>(sql, new { request.Email, request.Password });
                return count > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed for {Email}", request.Email);
                return false;
            }
            finally
            {
                if (conn != null && conn.State != System.Data.ConnectionState.Closed)
                {
                    await conn.CloseAsync();
                }
            }
        }
#if !V1_RELEASE
        /* Removing this functionality as it will not be required for V1 release
        *
        * The corresponding endpoints are currently disabled and will not be exposed in the initial version.
        * Future releases may include authentication features based on evolving requirements.
        */

        public async Task<(bool Success, string Message, UserProfileResponse? Profile)> UserProfile(UserProfileRequest request)
        {
            var sql = @"SELECT FirstName, LastName, Email, Region, Password, AvatarPath 
                FROM Users 
                WHERE Email = @Email";

            SqlConnection? conn = null;
            try
            {
                conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();

                var profile = await conn.QuerySingleOrDefaultAsync<UserProfileResponse>(sql, new { request.Email });

                if (profile != null)
                    return (true, "Profile retrieved successfully", profile);

                return (false, "User not found", null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving profile for {Email}", request.Email);
                return (false, "Error retrieving profile", null);
            }
            finally
            {
                if (conn != null && conn.State != System.Data.ConnectionState.Closed)
                {
                    await conn.CloseAsync();
                }
            }
        }


        public async Task<(bool Success, string Message)> UpdateUserProfileAsync(UpdateProfileRequest request)
        {
            var (userExists, _, _) = await UserProfile(new UserProfileRequest { Email = request.Email });

            if (!userExists)
            {
                return (false, "User not found");
            }

            var sql = @"UPDATE Users 
                SET LastName = @LastName,
                    Region = @Region,
                    Password = @Password,
                    AvatarPath = @ImageUrl  
                WHERE Email = @Email";

            SqlConnection? conn = null;
            try
            {
                conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();

                var rowsAffected = await conn.ExecuteAsync(sql, request);

                return rowsAffected > 0
                    ? (true, "Profile updated successfully")
                    : (false, "Failed to update profile");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for User: {Email}", request.Email);
                return (false, "Unable to update profile at this time.");
            }
            finally
            {
                if (conn != null && conn.State != System.Data.ConnectionState.Closed)
                {
                    await conn.CloseAsync();
                }
            }
        }
#endif

        public async Task<(bool Success, string Message)> ConfirmAttendanceAsync(ConfirmAttendanceRequest request)
        {
            //Still to check 
#if !V1_RELEASE
            var (userExists, _, _) = await UserProfile(new UserProfileRequest { Email = request.Email });

            if (!userExists)
            {
                return (false, "User not found");
            }
#endif

            //var sql = @"UPDATE Users 
            //    SET Attending = @Attending, FunFact = @FunFact , RequireAccomodation = @RequireAccomodation, DietaryRequirements = @DietaryRequirements, Roommate = @Roommate
            //    WHERE Email = @Email";

            var sql = @"UPDATE Users 
                SET Attending = @Attending, FunFact = @FunFact, DietaryRequirements = @DietaryRequirements, Roommate = @Roommate
                WHERE Email = @Email";

            SqlConnection? conn = null;
            try
            {
                conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();

                var rowsAffected = await conn.ExecuteAsync(sql, request);

                return rowsAffected > 0
                    ? (true, "Profile updated successfully")
                    : (false, "Failed to update profile");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for User: {Email}", request.Email);
                return (false, "Unable to update profile at this time. message/n" + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State != System.Data.ConnectionState.Closed)
                {
                    await conn.CloseAsync();
                }
            }
        }


        public async Task<(bool Success, string Message)> ConfirmTravelAsync(ConfirmTravelRequest request)
        {
            #if !V1_RELEASE
            var (userExists, _, _) = await UserProfile(new UserProfileRequest { Email = request.Email });

            if (!userExists)
            {
                return (false, "User not found");
            }
            #endif

            var sql = @"UPDATE Users 
                SET Travel = @Travel, 
                    ArrivalTimeOffice = @ArrivalTimeOffice, 
                    ArrivalTimeVenue = @ArrivalTimeVenue
                WHERE Email = @Email";

            SqlConnection? conn = null;
            try
            {
                conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();

                var rowsAffected = await conn.ExecuteAsync(sql, request);

                return rowsAffected > 0
                    ? (true, "Profile updated successfully")
                    : (false, "Failed to update profile");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for User: {Email}", request.Email);
                return (false, "Unable to update profile at this time. message/n" + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State != System.Data.ConnectionState.Closed)
                {
                    await conn.CloseAsync();
                }
            }
        }

        public async Task<(bool Success, string Message, int Count)> GetConfirmedAttendeeCountAsync()
        {
            var sql = "SELECT COUNT(1) FROM Users WHERE Attending = 'yes'";

            SqlConnection? conn = null;
            try
            {
                conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();

                var count = await conn.ExecuteScalarAsync<int>(sql);

                return (true, "Confirmed attendee count retrieved successfully", count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving confirmed attendee count");
                return (false, "Error retrieving attendee count", 0);
            }
            finally
            {
                if (conn != null && conn.State != System.Data.ConnectionState.Closed)
                {
                    await conn.CloseAsync();
                }
            }
        }

    }
}
