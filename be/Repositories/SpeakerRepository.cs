using AD_D_Summit_BackEnd.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace AD_D_Summit_BackEnd.Repositories
{
    public class SpeakerRepository : ISpeakerRepository
    {
        private readonly IConfiguration _config;
        private readonly ILogger<SpeakerRepository> _logger;
        private SqlConnection conn;

        public SpeakerRepository(IConfiguration config, ILogger<SpeakerRepository> logger)
        {
            _config = config;
            _logger = logger;
            conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        }
        public async Task<(bool Success, string Message, IEnumerable<Speaker>? Speakers)> GetAllAsync()
        {
            var sql = @"SELECT Id, FirstName, LastName, Expertise, Region, Rating, TalksGiven, YearsExperience, Satisfaction, Bio, ImageUrl FROM Speaker";
            try
            {
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();

                var speakers = await conn.QueryAsync<Speaker>(sql);
                return (true, "Speakers retrieved successfully.", speakers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving speakers.");
                return (false, $"Error retrieving speakers: {ex.Message}", null);
            }
        }

        public async Task<(bool Success, string Message, Speaker? Speaker)> GetByIdAsync(int id)
        {
            var sql = @"SELECT Id, FirstName, LastName, Expertise, Region, Rating, TalksGiven, YearsExperience, Satisfaction, Bio, ImageUrl FROM Speaker WHERE Id = @Id";
            try
            {
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();

                var speaker = await conn.QuerySingleOrDefaultAsync<Speaker>(sql, new { Id = id });

                if (speaker != null)
                    return (true, "Speaker found.", speaker);

                return (false, "Speaker not found.", null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving speaker with ID: {Id}", id);
                return (false, $"Error retrieving speaker: {ex.Message}", null);
            }
        }
        public async Task<(bool Success, string Message)> AddSpeakerAsync(SpeakerUploadRequest request, string? imageUrl)
        {
            var sql = @"
            INSERT INTO Speaker (FirstName, LastName, Expertise, Rating, Region, TalksGiven, YearsExperience, Satisfaction, Bio, ImageUrl)
            VALUES (@FirstName, @LastName, @Expertise, @Rating, @Region, @TalksGiven, @YearsExperience, @Satisfaction, @Bio, @ImageUrl)
        ";

            SqlConnection? conn = null;
            try
            {
                conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();

                var parameters = new
                {
                    request.FirstName,
                    request.LastName,
                    request.Expertise,
                    request.Rating,
                    request.Region,
                    request.TalksGiven,
                    request.YearsExperience,
                    request.Satisfaction,
                    request.Bio,
                    ImageUrl = imageUrl
                };

                var result = await conn.ExecuteAsync(sql, parameters);
                return result > 0
                    ? (true, "Speaker uploaded successfully")
                    : (false, "Failed to upload speaker");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading speaker: {FirstName} {LastName}", request.FirstName, request.LastName);
                return (false, "An error occurred while uploading speaker");
            }
            finally
            {
                if (conn != null && conn.State != System.Data.ConnectionState.Closed)
                {
                    await conn.CloseAsync();
                }
            }
        }
        public async Task<(bool Success, string Message)> UpdateSpeakerPhotoAsync(int id, string imageUrl)
        {
            var sql = @"UPDATE Speaker SET ImageUrl = @ImageUrl WHERE Id = @Id";
            try
            {
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();
                var result = await conn.ExecuteAsync(sql, new { Id = id, ImageUrl = imageUrl });
                return result > 0
                    ? (true, "Speaker photo updated successfully")
                    : (false, "Speaker not found or photo not updated");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating speaker photo for ID: {Id}", id);
                return (false, "An error occurred while updating speaker photo");
            }
        }
    }
}
