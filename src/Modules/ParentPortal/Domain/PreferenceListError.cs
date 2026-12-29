using System.Diagnostics;

namespace EduAllocate.Modules.ParentPortal.Domain;

public abstract record PreferenceListError
{
    private PreferenceListError() { }

    public sealed record PeriodClosed : PreferenceListError;
    public sealed record AlreadySubmitted : PreferenceListError;
    public sealed record StaleVersion : PreferenceListError;
    public sealed record DuplicateSpecialization : PreferenceListError;
    public sealed record EmptyList : PreferenceListError;
    public sealed record MissingExamGrade : PreferenceListError;
    public sealed record UnknownSpecialization : PreferenceListError;

    public string ToMessage() => this switch
    {
        PeriodClosed => "Perioada de opțiuni nu este deschisă.",
        AlreadySubmitted => "Lista a fost deja transmisă și nu mai poate fi modificată.",
        StaleVersion => "Lista a fost modificată între timp. Reîncarcă pagina.",
        DuplicateSpecialization => "O specializare apare de mai multe ori.",
        EmptyList => "O listă goală nu poate fi transmisă.",
        MissingExamGrade => "Lipsește nota la română sau la matematică.",
        UnknownSpecialization => "Una dintre specializări nu există.",
        _ => throw new UnreachableException(),
    };
}