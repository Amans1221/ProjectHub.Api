using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectHub.Api.Data;
using ProjectHub.Api.DTOs;
using ProjectHub.Api.Models;
using System.Security.Claims;

namespace ProjectHub.Api.Controllers;

[ApiController]
[Route("api/projects/{projectId:int}/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IMapper _mapper;

    public TasksController(ApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    // GET: api/projects/{projectId}/tasks
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskDto>>> List(int projectId)
    {
        var tasks = await _db.Tasks
            .Include(t => t.Assignee)
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();

        return tasks.Select(t => _mapper.Map<TaskDto>(t)).ToList();
    }

    // POST: api/projects/{projectId}/tasks
    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create(int projectId, TaskCreateDto dto)
    {
        var task = _mapper.Map<TaskItem>(dto);
        task.ProjectId = projectId;

        // assign current logged-in user as assignee if email available
        var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
        if (email != null)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user != null)
                task.AssigneeId = user.Id;
        }

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        await _db.Entry(task).Reference(t => t.Assignee).LoadAsync();

        return CreatedAtAction(nameof(List), new { projectId }, _mapper.Map<TaskDto>(task));
    }

    // PUT: api/projects/{projectId}/tasks/{taskId} → Edit/update
    [HttpPut("{taskId:int}")]
    public async Task<ActionResult<TaskDto>> Edit(int projectId, int taskId, TaskCreateDto dto)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId);
        if (task == null) return NotFound();

        _mapper.Map(dto, task); // update fields from DTO
        await _db.SaveChangesAsync();
        await _db.Entry(task).Reference(t => t.Assignee).LoadAsync();

        return Ok(_mapper.Map<TaskDto>(task));
    }

    // DELETE: api/projects/{projectId}/tasks/{taskId} → Delete task
    [HttpDelete("{taskId:int}")]
    public async Task<IActionResult> Delete(int projectId, int taskId)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId);
        if (task == null) return NotFound();

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();

        return NoContent(); // 204 standard response
    }

    // POST: api/projects/{projectId}/tasks/{taskId}/request-approval
    [HttpPost("{taskId:int}/request-approval")]
    public async Task<ActionResult> RequestApproval(int projectId, int taskId)
    {
        var task = await _db.Tasks
            .Include(t => t.Approval)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId);

        if (task == null) return NotFound();
        if (task.Approval != null) return BadRequest("Already requested");

        task.Approval = new Approval { TaskItemId = task.Id };
        await _db.SaveChangesAsync();

        return Ok();
    }
}
