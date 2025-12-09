using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Dapper;
using static Sample.Models.timesheetModels;

[ApiController]
[Route("api/[controller]")]
public class TimesheetsController : ControllerBase
{
    private readonly IConfiguration _config;
    public TimesheetsController(IConfiguration config) => _config = config;

    [HttpPost]
    public async Task<int> CreateTimesheet(Timesheet ts)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = @"INSERT INTO public.timesheets (user_id,week_start_date,week_end_date,status) 
                    VALUES (@UserId,@WeekStartDate,@WeekEndDate,'Draft') RETURNING timesheet_id";
        return await conn.ExecuteScalarAsync<int>(sql, ts);
    }

    [HttpGet("{userId}")]
    public async Task<IEnumerable<Timesheet>> GetUserTimesheets(int userId)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = @"SELECT * FROM public.timesheets WHERE user_id=@UserId";
        return await conn.QueryAsync<Timesheet>(sql, new { UserId = userId });
    }

    [HttpPut("{id}/submit")]
    public async Task<int> SubmitTimesheet(int id)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = @"UPDATE public.timesheets SET status='Submitted' WHERE timesheet_id=@Id";
        return await conn.ExecuteAsync(sql, new { Id = id });
    }

    [HttpPut("{id}/approve")]
    public async Task<int> ApproveTimesheet(int id, int managerId)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = @"UPDATE public.timesheets SET status='Approved' WHERE timesheet_id=@Id;
                    INSERT INTO public.approvals (timesheet_id,approved_by,approved_on,status) 
                    VALUES (@Id,@ManagerId,NOW(),'Approved')";
        return await conn.ExecuteAsync(sql, new { Id = id, ManagerId = managerId });
    }

    [HttpPut("{id}/reject")]
    public async Task<int> RejectTimesheet(int id, int managerId)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = @"UPDATE public.timesheets SET status='Rejected' WHERE timesheet_id=@Id;
                    INSERT INTO public.approvals (timesheet_id,approved_by,approved_on,status) 
                    VALUES (@Id,@ManagerId,NOW(),'Rejected')";
        return await conn.ExecuteAsync(sql, new { Id = id, ManagerId = managerId });
    }
}