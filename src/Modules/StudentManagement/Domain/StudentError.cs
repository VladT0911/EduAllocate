using System.Diagnostics;

namespace EduAllocate.Modules.StudentManagement.Domain;

public abstract record StudentError
{
    private StudentError() { }

    public sealed record InvalidCnp(CnpError Error) : StudentError;
    public sealed record InvalidName(PersonNameError Error) : StudentError;
    public sealed record InvalidGrade(string Field, GradeError Error) : StudentError;

    public string ToMessage() => this switch
    {
        InvalidCnp e => e.Error.ToMessage(),
        InvalidName e => e.Error.ToMessage(),
        InvalidGrade e => $"{e.Field}: {e.Error.ToMessage()}",
        _ => throw new UnreachableException(),
    };
}
