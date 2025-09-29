using AD_D_Summit_BackEnd.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace AD_D_Summit_BackEnd.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly IConfiguration _config;

        public EventRepository(IConfiguration config)
        {
            _config = config;
        }

        public async Task<IEnumerable<Event>> GetAllEventsAsync()
        {
            var sql = @"SELECT Id, Title, Description, Date, StartTime, EndTime, Location, Category 
                        FROM Events 
                        ORDER BY Date ASC, StartTime ASC";

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var events = await conn.QueryAsync<Event>(sql);
            return events;
        }

        public async Task<Event?> GetEventByIdAsync(int id)
        {
            var sql = @"SELECT Id, Title, Description, Date, StartTime, EndTime, Location, Category 
                        FROM Events 
                        WHERE Id = @Id";

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            return await conn.QueryFirstOrDefaultAsync<Event>(sql, new { Id = id });
        }
    }
}
