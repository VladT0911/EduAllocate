using System.Diagnostics;

namespace EduAllocate.Modules.AdmissionConfiguration.Domain;

public abstract record PreferenceWindowError
{
    private PreferenceWindowError() { }

    public sealed record MissingDate : PreferenceWindowError;
    public sealed record ClosesNotAfterOpens : PreferenceWindowError;

    public string ToMessage() => this switch
    {
        MissingDate => "Ambele date sunt obligatorii.",
        ClosesNotAfterOpens => "Termenul-limită trebuie să fie după data deschiderii.",
        _ => throw new UnreachableException(),
    };
}