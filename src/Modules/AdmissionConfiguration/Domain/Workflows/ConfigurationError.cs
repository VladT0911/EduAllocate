using System.Diagnostics;

namespace EduAllocate.Modules.AdmissionConfiguration.Domain.Workflows;

public abstract record ConfigurationError
{
    private ConfigurationError() { }

    public sealed record InvalidData(IReadOnlyList<string> Messages) : ConfigurationError;
    public sealed record NotFound(int Id) : ConfigurationError;
    public sealed record AllocationStarted : ConfigurationError;
    public sealed record ChosenByParent : ConfigurationError;

    public IReadOnlyList<string> ToMessages() => this switch
    {
        InvalidData e => e.Messages,
        NotFound e => [$"Not found: {e.Id}."],
        AllocationStarted => ["High schools cannot change after the allocation."],
        ChosenByParent => ["A parent has already chosen this specialization."],
        _ => throw new UnreachableException(),
    };
}
