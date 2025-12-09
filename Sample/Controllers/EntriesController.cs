using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Dapper;
using static Sample.Models.timesheetModels;

[ApiController]
[Route("api/[controller]")]
public class EntriesController : ControllerBase
{
    private readonly IConfiguration _config;
    public EntriesController(IConfiguration config) => _config = config;

    [HttpPost]
    public async Task<int> AddEntry(TimesheetEntry entry)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = @"INSERT INTO public.timesheet_entries 
                    (timesheet_id,task_id,date,hours_worked,notes) 
                    VALUES (@TimesheetId,@TaskId,@Date,@HoursWorked,@Notes) RETURNING entry_id";
        return await conn.ExecuteScalarAsync<int>(sql, entry);
    }

// this is the put method
    [HttpPut("{id}")]
    public async Task<int> UpdateEntry(int id, TimesheetEntry entry)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = @"UPDATE public.timesheet_entries 
                    SET task_id=@TaskId,date=@Date,hours_worked=@HoursWorked,notes=@Notes 
                    WHERE entry_id=@Id";
        return await conn.ExecuteAsync(sql, new { Id = id, entry.TaskId, entry.Date, entry.HoursWorked, entry.Notes });
    }

    [HttpDelete("{id}")]
    public async Task<int> DeleteEntry(int id)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = @"DELETE FROM public.timesheet_entries WHERE entry_id=@Id";
        return await conn.ExecuteAsync(sql, new { Id = id });
    }
}