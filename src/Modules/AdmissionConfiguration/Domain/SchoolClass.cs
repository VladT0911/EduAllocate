using System.Diagnostics;

namespace EduAllocate.Modules.AdmissionConfiguration.Domain;

public abstract record SchoolClass
{
    private SchoolClass() { }

    public sealed record Unvalidated(string? Name, int Capacity) : SchoolClass;
    public sealed record Validated(InstitutionName Name, Capacity Capacity) : SchoolClass;

    public TResult Match<TResult>(Func<Unvalidated, TResult> unvalidated, Func<Validated, TResult> validated) =>
        this switch
        {
            Unvalidated c => unvalidated(c),
            Validated c => validated(c),
            _ => throw new UnreachableException(),
        };
}
