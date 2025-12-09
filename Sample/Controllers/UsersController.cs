using Dapper;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using static Sample.Models.timesheetModels;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IConfiguration _config;
    public UsersController(IConfiguration config) => _config = config;

    [HttpGet]
    public async Task<IEnumerable<User>> GetUsers()
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        return await conn.QueryAsync<User>("SELECT * FROM public.users");
    }

    [HttpPost]
    public async Task<int> CreateUser(User user)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = @"INSERT INTO public.users (name,email,created_at) 
                    VALUES (@Name,@Email,NOW()) RETURNING user_id";
        return await conn.ExecuteScalarAsync<int>(sql, user);
    }

    [HttpPut("{id}")]
    public async Task<int> UpdateUser(int id, User user)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = @"UPDATE public.users SET name=@Name, email=@Email WHERE user_id=@Id";
        return await conn.ExecuteAsync(sql, new { Id = id, user.Name, user.Email });
    }

    [HttpDelete("{id}")]
    public async Task<int> DeleteUser(int id)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = @"DELETE FROM public.users WHERE user_id=@Id";
        return await conn.ExecuteAsync(sql, new { Id = id });
    }
}