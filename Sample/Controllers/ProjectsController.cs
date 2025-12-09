using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Dapper;
using static Sample.Models.timesheetModels;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IConfiguration _config;
    public ProjectsController(IConfiguration config) => _config = config;

    [HttpGet]
    public async Task<IEnumerable<Project>> GetProjects()
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        return await conn.QueryAsync<Project>("SELECT * FROM public.projects");
    }

    [HttpPost]
    public async Task<int> CreateProject(Project project)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = @"INSERT INTO public.projects (name,description,start_date,end_date) 
                    VALUES (@Name,@Description,@StartDate,@EndDate) RETURNING project_id";
        return await conn.ExecuteScalarAsync<int>(sql, project);
    }

    [HttpGet("{id}/tasks")]
    public async Task<IEnumerable<TaskItem>> GetTasks(int id)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        return await conn.QueryAsync<TaskItem>("SELECT * FROM public.tasks WHERE project_id=@Id", new { Id = id });
    }

    [HttpPost("{id}/tasks")]
    public async Task<int> CreateTask(int id, TaskItem task)
    {
        using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        var sql = @"INSERT INTO public.tasks (project_id,name,description) 
                    VALUES (@ProjectId,@Name,@Description) RETURNING task_id";
        return await conn.ExecuteScalarAsync<int>(sql, new { ProjectId = id, task.Name, task.Description });
    }
}