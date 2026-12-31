namespace EduAllocate.Modules.IdentityAccess.Domain;

public sealed record Account(string Username, PasswordHash PasswordHash, Role Role, int? StudentId, int? MiddleSchoolId = null);
