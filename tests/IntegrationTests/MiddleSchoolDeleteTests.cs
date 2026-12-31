using EduAllocate.API.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace IntegrationTests;

public class MiddleSchoolDeleteTests
{
    [Fact]
    public async Task DeleteSchool_RemovesItsStudentsAndLists()
    {
        CancellationToken ct = TestContext.Current.CancellationToken;
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync(ct);
        await using var db = new EduAllocateContext(
            new DbContextOptionsBuilder<EduAllocateContext>().UseSqlite(connection).Options);
        await db.Database.EnsureCreatedAsync(ct);
        TestData.Seed(db, TimeProvider.System);

        await db.MiddleSchools.Where(s => s.Id == 1).ExecuteDeleteAsync(ct);

        Assert.Equal(5, await db.Students.CountAsync(ct));
        Assert.False(await db.PreferenceLists.AnyAsync(l => l.StudentId <= 5, ct));
        Assert.Equal(3, await db.PreferenceLists.CountAsync(ct));
    }
}
