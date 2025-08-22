using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectHub.Api.Data;
using ProjectHub.Api.DTOs;
using ProjectHub.Api.Models;
using System.Security.Claims;

namespace ProjectHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IMapper _mapper;

    public ProjectsController(ApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    // GET: api/Projects
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<ProjectDto>>> GetAll()
    {
        var list = await _db.Projects
            .Include(p => p.Owner)
            .ProjectTo<ProjectDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
        return Ok(list);
    }

    // GET: api/Projects/{id}
    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<ProjectDto>> GetById(int id)
    {
        var project = await _db.Projects.Include(p => p.Owner).SingleOrDefaultAsync(p => p.Id == id);
        if (project == null) return NotFound();
        return _mapper.Map<ProjectDto>(project);
    }

    // POST: api/Projects
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ProjectDto>> Create(ProjectCreateDto dto)
    {
        var uid = int.Parse(User.FindFirstValue("uid")!);
        var project = _mapper.Map<Project>(dto);
        project.OwnerId = uid;

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();
        await _db.Entry(project).Reference(p => p.Owner).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = project.Id }, _mapper.Map<ProjectDto>(project));
    }

    // PUT: api/Projects/{id} → Edit/update
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<ProjectDto>> Edit(int id, ProjectCreateDto dto)
    {
        var project = await _db.Projects.FindAsync(id);
        if (project == null) return NotFound();

        // Optionally: only allow owner or admin to edit
        var uid = int.Parse(User.FindFirstValue("uid")!);
        if (project.OwnerId != uid && !User.IsInRole("Admin"))
            return Forbid();

        _mapper.Map(dto, project); // map DTO values to existing entity
        await _db.SaveChangesAsync();

        await _db.Entry(project).Reference(p => p.Owner).LoadAsync();
        return Ok(_mapper.Map<ProjectDto>(project));
    }

    // DELETE: api/Projects/{id}
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await _db.Projects.FindAsync(id);
        if (project == null) return NotFound();

        // Optionally: only allow owner or admin to delete
        var uid = int.Parse(User.FindFirstValue("uid")!);
        if (project.OwnerId != uid && !User.IsInRole("Admin"))
            return Forbid();

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
