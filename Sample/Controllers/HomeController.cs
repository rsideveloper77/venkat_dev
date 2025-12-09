using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Dapper;

namespace Sample.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        private readonly IConfiguration _config;

        public HomeController(IConfiguration config)
        {
            _config = config;
        }

        [HttpGet]
        [Route("Users")]
        public async Task<IEnumerable<Users>> GetUsers()
        {
            string connString = _config.GetConnectionString("DefaultConnection") ?? String.Empty;

            if (string.IsNullOrWhiteSpace(connString))
                throw new Exception("Connection string is EMPTY!");

            using var conn = new NpgsqlConnection(connString);

            var sql = "SELECT * FROM public.users";

            var users = await conn.QueryAsync<Users>(sql);

            return users;
        }

        public class Users
        {
            public int user_id { get; set; }
            public string name { get; set; }
            public string email { get; set; }
            public DateTime created_at { get; set; }
        }

    }
}
