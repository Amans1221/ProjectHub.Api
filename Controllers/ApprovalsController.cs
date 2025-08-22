using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectHub.Api.Data;
using ProjectHub.Api.DTOs;
using ProjectHub.Api.Models;

namespace ProjectHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles="Admin,Manager")]
public class ApprovalsController : ControllerBase {
    private readonly ApplicationDbContext _db;
    public ApprovalsController(ApplicationDbContext db) { _db = db; }

    [HttpGet]
    public async Task<ActionResult> List()
    {
        var list = await _db.Approvals
            .Include(a => a.TaskItem)
                .ThenInclude(t => t.Project)
            .Include(a => a.TaskItem)
                .ThenInclude(t => t.Assignee)   // 👈 Add this line
            .ToListAsync();

        return Ok(list.Select(a => new {
            Id = a.Id,
            Title = a.TaskItem!.Title,
            RequestedBy = a.TaskItem!.Assignee?.Email ?? "(unknown)",
            Status = a.Status.ToString()
        }));
    }





    [HttpPost("{id:int}")]
    public async Task<ActionResult> Decide(int id, ApproveDto dto) {
        var approval = await _db.Approvals
            .Include(a => a.TaskItem)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (approval == null) return NotFound();

        approval.Status = dto.Approve ? ApprovalStatus.Approved : ApprovalStatus.Rejected;
        approval.Comment = dto.Comment;
        await _db.SaveChangesAsync();

        return Ok(new {
            approval.Id,
            approval.Status,
            approval.Comment
        });
    }
}
