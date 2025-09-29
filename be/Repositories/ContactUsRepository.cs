using AD_D_Summit_BackEnd.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace AD_D_Summit_BackEnd.Repositories
{
    public class ContactUsRepository : IContactUsRepository
    {
        private readonly IConfiguration _config;
        private SqlConnection conn;

        public ContactUsRepository(IConfiguration config)
        {
            _config = config;
            conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        }
        public async Task<bool> CreateContactusRequest(ContactUs request)
        {
            var sql = @"INSERT INTO ContactUs (FirstName, LastName, Email, Message)
                       VALUES (@FirstName, @LastName, @Email, @Message)";

            var result = await conn.ExecuteAsync(sql, request);
            return result > 0;
        }
    }
}
