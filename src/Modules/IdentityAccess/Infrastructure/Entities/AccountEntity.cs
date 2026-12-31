using EduAllocate.Modules.IdentityAccess.Domain;
namespace EduAllocate.Modules.IdentityAccess.Infrastructure.Entities;

/// <summary>EF entity for one database row.</summary>
public sealed class AccountEntity
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public required string PasswordHash { get; set; }
    public Role Role { get; set; }
    public int? StudentId { get; set; }
    public int? MiddleSchoolId { get; set; }
}
