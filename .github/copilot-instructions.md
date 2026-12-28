# GitHub Copilot Instructions for a Functional DDD Project

These rules describe the style used throughout the PSSC labs (see `../Lucrarea-03/Exemple/Examples.Domain/` for the reference implementation). The project targets **.NET 10 / C# 14**; several rules below rely on C# 14 syntax (`extension` blocks, the `field` keyword) that does not compile on older SDKs.

## Code Style and Patterns

### Value Objects
Use `sealed record` types with a private constructor and a smart constructor that returns a `Result` instead of throwing:
- Private constructor that only assigns — no validation logic inside it
- Static `Create` (for typed input) and/or `Parse` (for text input) methods that return `Result<T, TError>`
- A dedicated error type per value object: a single `sealed record` if there is one failure mode, or a closed `abstract record` hierarchy if there are several
- Get-only properties (`{ get; }`), never `{ get; set; }`
- Normalisation (rounding, trimming, canonical casing) happens in the `init` accessor using the C# 14 `field` keyword, so every write path goes through it
- Override `ToString()`, culture-invariant

Example pattern:
```csharp
public sealed record Grade
{
    public const decimal Minimum = 0m;
    public const decimal Maximum = 10m;
    public const int Scale = 2;

    // C# 14 `field`: the single write path, so normalization applies everywhere, including `with`.
    public decimal Value { get; private init => field = Normalize(value); }

    private Grade(decimal value) => Value = value;

    public static Result<Grade, GradeError> Create(decimal value) =>
        Normalize(value) is > Minimum and <= Maximum ? new Grade(value) : new GradeError.OutOfRange(value);

    public static Result<Grade, GradeError> Parse(string? raw) =>
        decimal.TryParse(raw, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal value)
            ? Create(value)
            : new GradeError.NotANumber(raw);

    public override string ToString() => Value.ToString("0.##", CultureInfo.InvariantCulture);

    private static decimal Normalize(decimal value) => decimal.Round(value, Scale, MidpointRounding.AwayFromZero);
}

public abstract record GradeError
{
    private GradeError() { }
    public sealed record NotANumber(string? Raw) : GradeError;
    public sealed record OutOfRange(decimal Value) : GradeError;
}
```

### Entity States
Model entity lifecycle as a **closed choice type**: an `abstract record` with a private constructor and nested `sealed record` states.
- No marker interface, no open hierarchy — the base type itself is the closed union
- Each state is a nested `sealed record` (positional where that stays readable)
- Use `IReadOnlyList<T>`/`IReadOnlySet<T>` for collections, never `List<T>` or arrays
- **No `InvalidEntity` state.** A failed transition is not a state of the entity — it is a `Result` failure (see "Errors" below). An entity's states describe things that *are*, not reasons something didn't happen.
- Provide a `Match<TResult>` fold on the base type for compiler-checked exhaustiveness

Example pattern:
```csharp
public abstract record Entity
{
    private Entity() { }

    public sealed record Unvalidated(string RawField1, string RawField2) : Entity;
    public sealed record Validated(Field1 Field1, Field2 Field2) : Entity;
    public sealed record Processed(Field1 Field1, ProcessedData Data) : Entity;

    public TResult Match<TResult>(
        Func<Unvalidated, TResult> unvalidated,
        Func<Validated, TResult> validated,
        Func<Processed, TResult> processed) => this switch
        {
            Unvalidated e => unvalidated(e),
            Validated e => validated(e),
            Processed e => processed(e),
            _ => throw new UnreachableException(),
        };
}
```

### Operations
Transform an entity from one state to the next as **pure static functions**, not a class hierarchy.
- No `DomainOperation<TEntity, TState, TResult>` base class, no `OnXxx` virtual hooks
- Each function takes **exactly the state it transforms** as its receiver — calling it on the wrong state is a compile error, not a silent no-op
- Write them as C# 14 extension blocks (`extension(Entity.Validated entity) { ... }`) on the state type, grouped into a module (`static class`) per transition
- A function that cannot fail is **total**: it returns the next state directly. A function that can fail returns `Result<NextState, IReadOnlyList<TError>>`
- Validation combines several independent checks with `Result.Combine` (or `Traverse`/`Sequence` across a list) so **all** errors are reported, not just the first
- Dependencies (existence checks, the clock) are plain function parameters, never `Func<Input, Output>` fields on a class

Example pattern:
```csharp
public static class EntityValidation
{
    extension(Entity.Unvalidated entity)
    {
        public Result<Entity.Validated, IReadOnlyList<ValidationError>> Validate(IReadOnlySet<Id> known) =>
            Result.Combine(
                Field1.Parse(entity.RawField1).MapError(e => (ValidationError)new ValidationError.InvalidField1(e)),
                Field2.Parse(entity.RawField2).MapError(e => (ValidationError)new ValidationError.InvalidField2(e)),
                (field1, field2) => new Entity.Validated(field1, field2));
    }
}

public static class EntityProcessing
{
    extension(Entity.Validated entity)
    {
        // Total: every Validated entity can be processed, so no Result is needed.
        public Entity.Processed Process() => new(entity.Field1, Compute(entity));
    }
}
```
> **C# 14 gotcha**: an extension member with its own generic parameter (like `MapError<TOut>`) does not resolve when you pass that type argument explicitly (`.MapError<ValidationError>(...)`). Cast the lambda's return expression to the target type instead — `.MapError(e => (ValidationError)new ValidationError.InvalidField1(e))` — and let ordinary inference pick it up.

### Workflows
Compose operations into a business process, following **impure → pure → impure** (load state, run pure logic, persist).
- A `public static Result<FinalState, WorkflowError> Publish(command, dependencies, now)` pure core, built by `Map`/`Bind`-chaining the operations above
- An instance `ExecuteAsync(command, CancellationToken)` on a class that loads what the pure core needs through injected ports, calls the pure core, persists on the success branch (`TapAsync`), and maps the result to the event
- No business logic outside the pure core — the workflow only composes
- The clock is a parameter (`DateTimeOffset now` in the pure core, `TimeProvider` injected in the impure shell) — **never `DateTime.Now`** inside domain code
- **Never catch exceptions** in the workflow: an exception here is an infrastructure failure, not a validation failure, and must propagate to the edge (API, console)

Example pattern:
```csharp
public sealed class ProcessEntityWorkflow(IEntityRepository repository, TimeProvider clock)
{
    public async Task<Result<EntityProcessedEvent, WorkflowError>> ExecuteAsync(ProcessEntityCommand command, CancellationToken ct)
    {
        IReadOnlySet<Id> known = await repository.GetKnownAsync(command.Ids, ct);
        Result<Entity.Processed, WorkflowError> processed = Publish(command, known, clock.GetUtcNow());
        return await processed.TapAsync(entity => repository.SaveAsync(entity, ct)).Map(entity => entity.ToEvent());
    }

    public static Result<Entity.Processed, WorkflowError> Publish(ProcessEntityCommand command, IReadOnlySet<Id> known, DateTimeOffset now) =>
        new Entity.Unvalidated(command.RawField1, command.RawField2)
            .Validate(known)
            .MapError(errors => (WorkflowError)new WorkflowError.Validation(errors))
            .Map(validated => validated.Process());
}
```

### Events
Represent the workflow's outcome using a plain event record — **not** a discriminated union of succeeded/failed.
- One `sealed record NounVerbedEvent` per successful outcome, past tense, only the data other contexts need
- **No failure event.** Failure is a `Result.Error` value (see "Errors"), not something that happened — only success is worth announcing to other contexts
- Produced from the final state via a `ToEvent()` extension, e.g. `extension(Entity.Processed entity) { public EntityProcessedEvent ToEvent() => new(...); }`

Example pattern:
```csharp
public sealed record EntityProcessedEvent(ProcessedData Data, DateTimeOffset ProcessedAt);
```

### Errors
Represent a workflow's failure as a **closed error type**, not an exception and not an entity state.
- `abstract record WorkflowError` (private constructor, nested `sealed record` cases) for the workflow, and a similar closed hierarchy per value object (`GradeError`, etc.) or per validation step (`ValidationError`)
- A `ToMessage()`/`ToMessages()` method on the error type renders it to text — used by the console or mapped to an HTTP `ValidationProblemDetails` at the API edge
- Exceptions are reserved for things that are actually exceptional: infrastructure failures (a dropped database connection) or corrupted data (a row in your own database that fails a smart constructor) — never for expected validation failures

## Naming Conventions

### Commands
Format: `VerbNounCommand`
- Examples: `ScheduleExamCommand`, `AllocateRoomCommand`, `PlaceOrderCommand`

### Events
Format: `NounVerbedEvent` (past tense)
- Examples: `ExamScheduledEvent`, `RoomAllocatedEvent`, `OrderPlacedEvent`

### Errors
Format: `VerbNounError` for the workflow error, `NounError` for a value object's error
- Examples: `PublishExamError`, `GradeError`, `ValidationError`

### Operations (modules)
Format: `NounVerb` module exposing verb-named functions, e.g. `ExamValidation.Validate`, `ExamCalculation.Calculate`
- Examples: `ValidateExamOperation` → `ExamValidation.Validate`, `CalculateScoreOperation` → `ScoreCalculation.Calculate`

### Value Objects
Format: Domain-specific nouns
- Clear, unambiguous domain terms; avoid generic names like "Value" or "Data"
- Examples: `StudentId`, `ExamDate`, `CourseCode`, `EmailAddress`, `PhoneNumber`

### Entity States
Format: `Entity.State` (state nested inside the entity's closed type)
- Examples: `Exam.Unvalidated`, `Exam.Validated`, `Exam.Published`

## Project Structure
```
Domain/
├── ValueObjects/
│   ├── Grade.cs
│   ├── GradeError.cs
│   └── StudentRegistrationNumber.cs
├── States/
│   ├── Exam.cs
│   ├── UnvalidatedStudentGrade.cs
│   └── ValidatedStudentGrade.cs
├── Commands/
│   └── PublishExamCommand.cs
├── Events/
│   └── ExamPublishedEvent.cs
├── Errors/
│   ├── ValidationError.cs
│   └── PublishExamError.cs
├── Operations/
│   ├── ExamValidation.cs
│   ├── ExamCalculation.cs
│   └── ExamPublishing.cs
├── Workflows/
│   └── PublishExamWorkflow.cs
└── Repositories/
    ├── IStudentsRepository.cs
    └── IGradesRepository.cs
```

## Important Rules

### Value Objects
1. **Always private constructor** — prevents direct instantiation
2. **Always implement `Create` and/or `Parse`** — returning `Result<T, TError>`, for safe construction
3. **Always immutable** — use `{ get; }` only, never `{ get; set; }`
4. **Never throw from a smart constructor** — invalid input is a `Result.Error`, not an exception
5. **Never use external dependencies in a smart constructor** — only format/structure validation; existence checks belong in an operation

### Entity States
1. **Always a closed choice type** — `abstract record` with a private constructor, nested `sealed record` states
2. **Always `IReadOnlyList`/`IReadOnlySet`** for collections — never `List<T>` or arrays
3. **Never an `InvalidEntity` state** — a failed transition is a `Result` failure, not a state
4. **Always provide `Match`** for compiler-checked exhaustive folding
5. **Never allow impossible states** — a field that cannot legitimately vary independently belongs inside the state that needs it, not as a nullable on every state

### Operations
1. **Always a pure static function** — as a C# 14 extension member on the exact state it transforms
2. **Never a base class hierarchy** — no `DomainOperation`, no `OnXxx` virtual hooks
3. **Always inject dependencies as parameters** — not as constructor-captured `Func<,>` fields
4. **Always accumulate all validation errors** — `Result.Combine`/`Traverse`, never stop at the first
5. **Never mix concerns** — keep validation, calculation, and persistence in separate operations

### Workflows
1. **Always impure → pure → impure** — load, then a pure core, then persist
2. **Always inject dependencies** through the constructor of the impure shell; the pure core takes them as parameters
3. **Always start with `Unvalidated`** — built from the command
4. **Always end with an event on success** — via `ToEvent()`
5. **Never catch exceptions** — let infrastructure failures propagate

### Events
1. **Always success only** — no failure event; failure is `Result.Error`
2. **Always produced from the final state** — via a `ToEvent()` extension
3. **Never expose domain internals** — only the data another context needs

### Errors
1. **Always a closed `abstract record` hierarchy** — one case per distinct failure reason
2. **Always render with `ToMessage()`/`ToMessages()`** — not by relying on the default `record` `ToString()`
3. **If you add a custom `ToString()` override on the base type, mark it `sealed override`** — otherwise every derived record silently synthesizes its own and your override is never called
4. **Never use an error type for infrastructure failures** — those are exceptions

## Code Quality Standards

### General
- Target `net10.0`, enable nullable reference types (`<Nullable>enable</Nullable>`)
- Treat warnings as errors (`<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`)
- Use C# 14 features where they fit naturally: extension members, the `field` keyword, collection expressions, primary constructors — do not force them where a plain method/property reads better
- Follow SOLID principles; write self-documenting code with clear names

### Comments
- Use XML documentation comments for public APIs
- Explain WHY, not WHAT (code should be self-explanatory)
- Add comments for non-obvious business rules and for C# 14 gotchas future readers will hit (see the extension-member note above)

### Error Handling
- Model expected failures as `Result`, not exceptions
- Reserve exceptions for infrastructure failures and corrupted data
- Never swallow exceptions silently — a domain workflow has no `catch` at all

### Testing
- Use **xunit.v3** with plain `Assert` (no FluentAssertions — the license changed with v8)
- Value objects: test `Create`/`Parse` with valid, invalid and boundary cases
- Operations: test each transition, including that **all** validation errors are reported, not just the first
- Workflows: test the happy path and the failure path with fake ports (in-memory implementations of the repository interfaces)
- Use descriptive test names: `MethodName_Scenario_ExpectedResult`

## Solution Layout (Infrastructure Around the Domain)

The domain project has no dependency on EF Core, ASP.NET or Azure. Everything else references it, never the reverse.

```
Examples.Functional/            Result, Option, Unit and extensions
Examples.Domain/                Pure domain (see "Project Structure" above); ports live in Repositories/
Examples.Data/                  EF Core adapters for the domain ports + read models
Examples.Contracts/             Integration events and DTOs shared between contexts (data only)
Examples.Events/                Messaging ports: IEventSender, IEventListener, IEventHandler<T>, IIntegrationEvent
Examples.Events.ServiceBus/     Azure Service Bus + CloudEvents implementation of the ports
Examples.Api/                   ASP.NET Core minimal API (composition root + HTTP edge)
Examples.<Context>.EventProcessor/  Worker service that subscribes and handles events (composition root)
Examples.Domain.Tests/          xunit.v3 tests (domain only, with fake ports)
```
Rules:
- Only `Examples.Api` and the `EventProcessor` host (the composition roots) wire concrete implementations to abstractions.
- `Examples.Events` (ports) and `Examples.Events.ServiceBus` (adapter) are separate projects so handlers never see Azure types.
- Package versions are managed centrally in `Directory.Packages.props` (`ManagePackageVersionsCentrally`). A `.csproj` never contains `Version="..."`.
- Shared compiler settings live in `Directory.Build.props` (`net10.0`, `LangVersion 14`, nullable, `TreatWarningsAsErrors`, `GenerateDocumentationFile`). Do not repeat them in project files.

## Entity Framework Core (`Examples.Data`)

EF Core is an **adapter** that implements domain ports. It must never leak into the domain.

### Entities
- EF entities are plain mutable classes, **separate from domain types** (`StudentEntity`, `GradeEntity`). They are never value objects or states. Document that in the XML summary.
- Name them `<Noun>Entity`, one file per entity under `Entities/`, `sealed`, with `{ get; set; }` properties.
- Non-nullable strings use `required`. Optional columns are nullable (`decimal?`). A required navigation is initialised with `= null!`. An optional navigation is nullable (`GradeEntity? Grade`).

### DbContext
- `public sealed class XContext(DbContextOptions<XContext> options) : DbContext(options)`, using a primary constructor.
- Expose `DbSet<T>` as expression-bodied properties: `public DbSet<StudentEntity> Students => Set<StudentEntity>();`.
- Configure everything with the **fluent API in `OnModelCreating`**, not data annotations, with one lambda per entity.
- Match the existing database schema exactly: `ToTable`, `HasKey`, `HasMaxLength`, `IsUnicode(false)` for `VARCHAR`, `HasPrecision(4, 2)` for decimals, `HasIndex(...).IsUnique().HasDatabaseName("UQ_...")`, and `HasConstraintName("FK_...")`.
- For one-to-one, use `HasOne(...).WithOne(...).HasForeignKey<TDependent>(...)`.
- Comment WHY a mapping exists (for example, a decimal precision that prevents silent truncation).

### Repositories (write side, implement domain ports)
- `public sealed class XRepository(XContext db) : IXRepository`. The interface lives in `Domain/Repositories`, the implementation in `Data/Repositories`.
- Every method is `async`, takes a `CancellationToken` as the last parameter, and passes it to EF (`ToListAsync(ct)`, `SaveChangesAsync(ct)`).
- Read only what is needed: `AsNoTracking()` plus `Select` of the needed column for existence checks. Return `IReadOnlySet<T>`/`IReadOnlyList<T>`.
- Filter with `Where(x => list.Contains(x.Col))` so it translates to a single `IN`. Guard the empty collection first and return early.
- Avoid N+1: load related rows in **one** query with `Include`, then index them in a `Dictionary`.
- **Upsert pattern**: load existing rows with `Include`, then `row = existing ?? db.Set.Add(new Entity { ... }).Entity`, assign the fields, and call `SaveChangesAsync` **once** per operation. The upsert key needs a unique index (`HasIndex(...).IsUnique()`).
- **Convert persisted rows back to domain types with the smart constructors.** If a row fails, that is corrupted data, so throw (`GetValueOrThrow(_ => new InvalidDataException(...))`) and do not return an error type.
- A "row vanished" race is an infrastructure failure: throw `InvalidOperationException`. Never catch and convert it to a `Result`.
- Map domain optionals to nullable columns with `option.Match(v => (decimal?)v.Value, () => null)`.

### Read models (query side)
- Read-only queries that do not go through the domain use a separate interface in `Data/Queries` (`IGradesQuery`) and a flat row record (`StudentGradeRow`).
- The implementation is `internal sealed`, uses `AsNoTracking()` and projects straight to the row record with `Select`. Handle optional navigations explicitly: `student.Grade == null ? null : student.Grade.Exam`. Sort deterministically (`OrderBy`).
- The API returns these rows directly from `GET` endpoints. They do not pass through workflows.

### Registration
Expose one extension method per infrastructure project. All repositories and queries are **scoped**, like the `DbContext`:
```csharp
public static IServiceCollection AddGradesData(this IServiceCollection services, string connectionString)
{
    services.AddDbContext<GradesContext>(options => options.UseSqlServer(connectionString));
    services.AddScoped<IStudentsRepository, StudentsRepository>();
    services.AddScoped<IGradesRepository, GradesRepository>();
    services.AddScoped<IGradesQuery, GradesQuery>();
    return services;
}
```
The connection string is read from `ConnectionStrings:DefaultConnection`. Fail fast at startup if it is missing, with `?? throw new InvalidOperationException("... appsettings.json or dotnet user-secrets")`. Never hard-code secrets. Use `user-secrets` or environment variables (`ConnectionStrings__ServiceBus`).

## Dependency Injection

- **Composition root only**: `new` and `services.Add*` calls live in `Program.cs` and `Add*` extension methods. Domain and workflow code only receive abstractions.
- Constructor injection with **primary constructors** everywhere (`class X(IDep dep, ILogger<X> logger)`).
- Lifetimes:
  | Lifetime | Used for |
  |---|---|
  | Scoped | `DbContext`, repositories, queries, workflows (`AddScoped<PublishExamWorkflow>()`), event handlers |
  | Singleton | `TimeProvider.System`, `ServiceBusClient`, event sender, event listener, event dispatchers |
  | Hosted service | the Worker that starts the listener |
- Inject `TimeProvider` (`AddSingleton(TimeProvider.System)`), never use `DateTime.Now`. Tests supply a `FixedTimeProvider`.
- Each infrastructure project exposes `AddXxx(this IServiceCollection ...)` returning the `IServiceCollection` (or a small builder) so `Program.cs` stays declarative.
- Use `TryAdd*` inside library extension methods so the host can override them.
- **Options pattern**: one `sealed class XOptions` per concern with `public const string SectionName`, `[Required(AllowEmptyStrings = false)]` on required values and `{ get; set; }` with defaults. Register with:
  ```csharp
  builder.Services.AddOptions<MessagingOptions>()
      .Bind(builder.Configuration.GetSection(MessagingOptions.SectionName))
      .ValidateDataAnnotations()
      .ValidateOnStart();
  ```
  Consumers inject `IOptions<T>` and read `.Value`.
- Singletons must not capture scoped services. A singleton that needs scoped services (the dispatcher) takes `IServiceScopeFactory` and creates a scope per message (`await using var scope = scopeFactory.CreateAsyncScope()`).
- Azure clients are registered with `AddAzureClients(azure => azure.AddServiceBusClient(connectionString))` (`Microsoft.Extensions.Azure`).
- Use source-generated logging (`[LoggerMessage]` on `partial` classes with `static partial void LogX(ILogger, ...)`) rather than `logger.LogInformation(...)`.

## Web API (`Examples.Api`, minimal APIs)

### Structure
```
Endpoints/   <Feature>Endpoints.cs        static class with MapXxx(this IEndpointRouteBuilder)
Mapping/     <Type>Mapping.cs             C# 14 extension blocks: JSON <-> domain, domain event -> integration event, error -> HTTP
Models/      InputXxx.cs                  request records (the JSON shape)
Messaging/   MessagingOptions.cs          options bound from configuration
OpenApi/     <Api>DocumentTransformer.cs  OpenAPI document metadata
Program.cs
```

### Rules
- **Minimal APIs, no controllers.** Group routes with `app.MapGroup("/grades").WithTags("Grades")`. Give each endpoint `.WithName(...)` and `.WithSummary(...)`.
- Handlers are `private static async Task<Results<...>>` methods. Dependencies (workflow, ports, `IOptions<T>`, `CancellationToken`) are injected as parameters.
- Return **typed results**: `Results<Ok<T>, ValidationProblem>` with `TypedResults.Ok(...)`. This documents responses in OpenAPI without extra attributes.
- The request contract is deliberately **"dumb"** (`record InputGrade(string? RegistrationNumber, decimal? Exam, decimal? Activity)`). It does not repeat domain rules. Validation and error reporting belong to the domain.
- At the edge, convert the request to the workflow's unvalidated state in a mapping extension (`grade.ToUnvalidated()`). Use `CultureInfo.InvariantCulture` when turning numbers into text.
- Build the command, call `workflow.ExecuteAsync(command, ct)`, and fold the `Result` with `Match`:
  - Success: send the integration event, then return `TypedResults.Ok(response)`.
  - Failure: `error.ToValidationProblem()`, which returns HTTP 400 as RFC 9457 `ValidationProblem`.
- `PublishExamError.ToValidationProblem()` groups errors by `Code` into the `ValidationProblem` dictionary. Use `_ => throw new UnreachableException()` for the default arm.
- Expected failures become 4xx. Everything else (infrastructure exceptions) reaches the global handler as a 500 ProblemDetails. Do **not** try/catch in endpoints.
- Response DTOs are `sealed record` types declared next to the endpoint class.
- Read endpoints call the query port and return `TypedResults.Ok(...)` directly.

### `Program.cs` checklist
```csharp
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddGradesData(connectionString);            // data adapters
builder.Services.AddScoped<PublishExamWorkflow>();           // workflow
builder.Services.AddSingleton(TimeProvider.System);          // clock
builder.Services.AddOptions<MessagingOptions>()...ValidateOnStart();
builder.Services.AddAzureClients(azure => azure.AddServiceBusClient(serviceBusConnectionString));
builder.Services.AddServiceBusEventSender(builder.Configuration);
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.RespectNullableAnnotations = true);
builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails =
    ctx => ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier);
builder.Services.AddOpenApi(o => o.AddDocumentTransformer<ExamplesApiDocumentTransformer>());

WebApplication app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Api v1"));
}
app.MapGrades();
app.Run();
```
- `RespectNullableAnnotations = true` makes non-nullable request properties required.
- OpenAPI uses built-in `Microsoft.AspNetCore.OpenApi` plus `Swashbuckle.AspNetCore.SwaggerUI` for the UI only, enabled only in Development. Fill in the document title, version and description with an `IOpenApiDocumentTransformer`. XML docs (`GenerateDocumentationFile`) feed the generated descriptions.
- Configuration lives in `appsettings.json`: `ConnectionStrings:DefaultConnection`, `ConnectionStrings:ServiceBus`, and a `Messaging` section (`GradesTopic`). Topic names are never hard-coded in code.

## Publisher/Subscriber with Azure Service Bus

Domain events are internal. **Integration events** are the public contract that crosses contexts. The pipeline is:

`Workflow -> ExamPublishedEvent (domain) -> ToIntegrationEvent() -> IEventSender -> Service Bus topic -> subscription -> IEventListener -> IEventDispatcher -> IEventHandler<T>`

### Ports (`Examples.Events`, no Azure references)
```csharp
public interface IIntegrationEvent { static abstract string EventType { get; } }

public interface IEventSender
{
    Task SendAsync<TEvent>(TopicName topic, TEvent @event, CancellationToken ct) where TEvent : IIntegrationEvent;
}

public interface IEventHandler<in TEvent> where TEvent : IIntegrationEvent
{
    Task<EventProcessingResult> HandleAsync(TEvent @event, CancellationToken ct);
}

public interface IEventListener : IAsyncDisposable
{
    Task StartAsync(TopicName topic, SubscriptionName subscription, CancellationToken ct); // idempotent
    Task StopAsync(CancellationToken ct);
}

public enum EventProcessingResult { Completed, Retry, Failed }
```
- `TopicName` and `SubscriptionName` are `readonly record struct` value objects that reject null or whitespace (`ArgumentException.ThrowIfNullOrWhiteSpace`). Do not pass raw strings around.
- `EventType` is a **`static abstract` interface member**, not `typeof(T).Name`. The routing name is a stable, versioned contract (`"pssc.grades.published.v1"`), so renaming the class cannot silently break consumers. Increment the version suffix for breaking changes.
- Integration events live in `Examples.Contracts/Events` as `sealed record XxxEvent(...) : IIntegrationEvent`, with DTOs in `Contracts/Models`. They carry data only (no logic and no domain types).
- The handler's result tells the broker what to do: `Completed` completes the message, `Retry` abandons it for redelivery (transient failure), `Failed` dead-letters it (bad data). Handlers do not call broker APIs.

### Publishing (sender)
- `ServiceBusTopicEventSender` is `internal sealed`, a singleton, and implements `IEventSender` and `IAsyncDisposable`. It takes `ServiceBusClient`, `TimeProvider`, `IOptions<ServiceBusEventsOptions>` and `ILogger`.
- Messages use the **CloudEvents structured JSON** format (`CloudNative.CloudEvents.SystemTextJson`). Set `Id = Guid.NewGuid()`, `Type = TEvent.EventType`, `Source` (from options), `Time = clock.GetUtcNow()`, `DataContentType = application/json` and `Data = @event`. Encode with `JsonEventFormatter.EncodeStructuredModeMessage`.
- Build `ServiceBusMessage` with `MessageId = cloudEvent.Id`, `ContentType` from the formatter and `Subject = EventType`.
- Cache one `ServiceBusSender` per topic in a `ConcurrentDictionary<TopicName, ServiceBusSender>` with `GetOrAdd`, and dispose them in `DisposeAsync`.
- Publish **only after the workflow succeeded and the data was persisted**. There is no failure event. The endpoint (impure edge) sends it, not the domain.
- Registration: `services.AddServiceBusEventSender(configuration)` binds `ServiceBusEventsOptions` (section `ServiceBusEvents`, `Uri Source` default `urn:pssc:<app>`) and does `TryAddSingleton<IEventSender, ServiceBusTopicEventSender>()`.

### Subscribing (listener + dispatcher + handler)
- **Handler**: `internal sealed partial class XHandler(ILogger<XHandler> logger) : IEventHandler<XEvent>`. It does the work and returns an `EventProcessingResult`. Handlers are **idempotent**, because Service Bus delivers at least once.
- **Registration** (fluent builder):
  ```csharp
  builder.Services.AddServiceBusEventListener()
      .AddHandler<GradesPublishedEvent, GradesPublishedEventHandler>();
  ```
  `AddHandler<TEvent, THandler>` registers the handler as **scoped** and an `EventDispatcher<TEvent>` as a **singleton** `IEventDispatcher`.
- **`EventDispatcher<TEvent>`** deserializes the payload with `JsonSerializerOptions.Web`. A null result returns `Failed`. Otherwise it creates an async scope per message, resolves `IEventHandler<TEvent>` and calls it.
- **`ServiceBusTopicEventListener`** (singleton):
  - Builds a `FrozenDictionary<string, IEventDispatcher>` keyed by `EventType`. Duplicate event types fail at startup.
  - `StartAsync` is guarded by a `SemaphoreSlim` and creates `client.CreateProcessor(topic, subscription, new ServiceBusProcessorOptions { AutoCompleteMessages = false, MaxConcurrentCalls = 2 })`, so messages are settled manually.
  - Subscribes `ProcessMessageAsync` and `ProcessErrorAsync`, then calls `StartProcessingAsync`.
  - **Undecodable message** (`ArgumentException`/`FormatException`/`JsonException`): dead-letter with reason `InvalidCloudEvent`.
  - **Unknown `cloudEvent.Type`**: dead-letter with reason `NoHandler`.
  - **Handler result**: `Completed` calls `CompleteMessageAsync`, `Retry` calls `AbandonMessageAsync`, `Failed` calls `DeadLetterMessageAsync("HandlerFailed", ...)`.
  - **Do not catch handler exceptions generically.** An exception abandons the message, and the broker dead-letters it after `MaxDeliveryCount`.
  - `ProcessErrorAsync` only logs.
  - `StopAsync` stops processing. `DisposeAsync` disposes the processor and the semaphore.
- **Worker host**: a `BackgroundService` (`Worker`) injects `IEventListener` and `IOptions<EventProcessorOptions>`. It calls `listener.StartAsync(new TopicName(...), new SubscriptionName(...), stoppingToken)`, then waits with `Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken)`, because processing is push-based. It overrides `StopAsync` to call `listener.StopAsync` first. Register it with `AddHostedService<Worker>()`.
- The subscriber host is `Host.CreateApplicationBuilder(args)` with `EventProcessorOptions` (`TopicName`, `SubscriptionName`) bound from the `EventProcessor` section and validated on start.

### Broker configuration
- The local emulator is defined in `compose.yaml` (`servicebus-emulator`, AMQP on 5672) and its topology in `infra/servicebus/Config.json`. Every topic and subscription the code references must exist there.
- **Subscription names are per consuming context** (for example `accommodation`). Each context gets its own subscription, so every subscriber receives every event independently.
- Subscription defaults: `LockDuration PT1M`, `MaxDeliveryCount 5`, `DeadLetteringOnMessageExpiration true`.
- `ConnectionStrings:ServiceBus` comes from user-secrets or an environment variable. Never commit real connection strings.

### Testing messaging
- Keep tests at the domain level. Fake the ports (`IEventSender` recorders, in-memory repositories) and do not test against a live broker.
- Cover `ToIntegrationEvent()` mapping, handler results (`Completed`/`Retry`/`Failed`), and `EventType` uniqueness.

## Additional Naming Conventions

| Item | Pattern | Example |
|---|---|---|
| EF entity | `<Noun>Entity` | `StudentEntity` |
| DbContext | `<Area>Context` | `GradesContext` |
| Repository | `<Noun>sRepository` implementing `I<Noun>sRepository` | `GradesRepository` |
| Read model | `I<Noun>Query` + `<Noun>Row` | `IGradesQuery`, `StudentGradeRow` |
| Endpoints | `<Feature>Endpoints.MapXxx` | `GradesEndpoints.MapGrades` |
| Mapping module | `<Type>Mapping` with extension blocks | `InputGradeMapping.ToUnvalidated` |
| Integration event | `<Noun><Verb>Event`, `EventType = "<org>.<noun>.<verb>.v<N>"` | `GradesPublishedEvent` / `"pssc.grades.published.v1"` |
| Event handler | `<Event>Handler` | `GradesPublishedEventHandler` |
| Options | `<Concern>Options` with `SectionName` | `MessagingOptions`, `EventProcessorOptions` |
| DI extension | `Add<Thing>` | `AddGradesData`, `AddServiceBusEventSender` |

## Additional Important Rules

### Data access
1. **Never expose `DbContext` or EF entities outside `Examples.Data`**. The domain sees only ports and domain types.
2. **Always pass `CancellationToken`** and use the async EF APIs.
3. **Always one `SaveChangesAsync` per repository operation**, with no per-row saves.
4. **Always `AsNoTracking()`** on read-only queries.
5. **Never catch persistence exceptions** in repositories or workflows. Let them propagate to the exception handler.

### Web API
1. **Never put business rules in the API.** Map, call the workflow, map the result.
2. **Always return typed results** and convert domain errors to `ValidationProblem` (HTTP 400).
3. **Never read configuration directly in endpoints.** Use validated `IOptions<T>`.

### Messaging
1. **Always send integration events, not domain events**, through `IEventSender`, only after success.
2. **Always version `EventType`** and keep it as a constant in the contract.
3. **Always make handlers idempotent** and return an `EventProcessingResult` instead of throwing for expected failures.
4. **Never reference Azure types** outside `Examples.Events.ServiceBus` and the composition roots.
5. **Never settle messages in handlers.** The listener does it.

### Packages and build
- Pinned versions live only in `Directory.Packages.props`. Reference packages without `Version`.
- Warnings are errors. Fix warnings, do not suppress them (the only global suppressions are the documented ones in `Directory.Build.props`).
