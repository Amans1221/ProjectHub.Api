namespace ProjectHub.Api.DTOs;
public record ProjectCreateDto(string Name, string? Description, DateTime StartDate, DateTime? EndDate);
public record ProjectDto(int Id, string Name, string? Description, DateTime StartDate, DateTime? EndDate, string OwnerEmail);
public record TaskCreateDto(string Title, string? Description, int? AssigneeId);
public record TaskDto(int Id, string Title, string? Description, string Status, string? AssigneeEmail);
public record ApproveDto(string? Comment, bool Approve);
