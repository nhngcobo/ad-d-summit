using AD_D_Summit_BackEnd.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace AD_D_Summit_BackEnd.Repositories
{
    public class BreakoutRoomRepository : IBreakoutRoomRepository
    {
        private readonly IConfiguration _configuration;

        public BreakoutRoomRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IEnumerable<BreakoutRoom>> GetAllBreakoutRoomsAsync()
        {
            var query = "SELECT Id, EventId, RoomName, Topic, Participants, BreakoutRoomTitle FROM BreakoutRoom";
            using var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            return await conn.QueryAsync<BreakoutRoom>(query);
        }

        public async Task<IEnumerable<BreakoutRoom>> GetBreakoutRoomsByEventIdAsync(int eventId)
        {
            var query = "SELECT Id, EventId, RoomName, Topic, Participants, BreakoutRoomTitle FROM BreakoutRoom WHERE EventId = @EventId";
            using var conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            return await conn.QueryAsync<BreakoutRoom>(query, new { EventId = eventId });
        }
    }
}
