using System.Diagnostics;

namespace EduAllocate.Modules.AdmissionConfiguration.Domain;

public abstract record SchoolClassError
{
    private SchoolClassError() { }

    public sealed record InvalidName(InstitutionNameError Error) : SchoolClassError;
    public sealed record InvalidCapacity(CapacityError Error) : SchoolClassError;

    public string ToMessage() => this switch
    {
        InvalidName e => e.Error.ToMessage(),
        InvalidCapacity e => e.Error.ToMessage(),
        _ => throw new UnreachableException(),
    };
}
