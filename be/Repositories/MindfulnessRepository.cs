using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Threading.Tasks;
using AD_D_Summit_BackEnd.Models;

namespace AD_D_Summit_BackEnd.Repositories
{
    public class MindfulnessRepository : IMindfulnessRepository
    {
        private readonly IConfiguration _config;
        private SqlConnection conn;

        public MindfulnessRepository(IConfiguration config)
        {
            _config = config;
            conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        }

        public async Task<(bool Success, string Message, IEnumerable<Mindfulness>? mindfulnessesActivities)> GetAllAsync()
        {
            try
            {
                await conn.OpenAsync();
                var mindfulnessActivities = new List<Mindfulness>();

                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "SELECT Id, Title, Description, Duration, Date, StartTime, EndTime, Location FROM Mindfulness"; // Replace with your actual query
                    using var reader = await command.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            mindfulnessActivities.Add(new Mindfulness
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                Title = reader.GetString(reader.GetOrdinal("Title")),
                                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                                Duration = reader.GetInt32(reader.GetOrdinal("Duration")),
                                Date =  reader.GetDateTime(reader.GetOrdinal("Date")),
                                StartTime = reader.GetTimeSpan(reader.GetOrdinal("StartTime")),
                                EndTime =  reader.GetTimeSpan(reader.GetOrdinal("EndTime")),
                                Location =  reader.GetString(reader.GetOrdinal("Location"))
                            });
                        }
                    
                }

                return (true, "Data retrieved successfully", mindfulnessActivities);
            }
            catch (SqlException ex)
            {
                return (false, $"Database error: {ex.Message}", null);
            }
            finally
            {
                await conn.CloseAsync();
            }
        }
    }
}
