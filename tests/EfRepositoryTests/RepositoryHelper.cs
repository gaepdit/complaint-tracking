using Cts.Domain.Entities.Complaints;
using Cts.Domain.Entities.Offices;
using Cts.EfRepository.Contexts;
using Cts.EfRepository.Contexts.SeedDevData;
using Cts.EfRepository.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EfRepositoryTests;

public sealed class RepositoryHelper(DbContextOptions<AppDbContext> options) : IDisposable, IAsyncDisposable
{
    private AppDbContext Context { get; } = new(options);

    public static async Task<RepositoryHelper> CreateRepositoryHelperAsync()
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .UseAsyncSeeding((context, _, token) => context.SeedAllDataAsync(token))
            .LogTo(Console.WriteLine, events: [RelationalEventId.CommandExecuted])
            .EnableDetailedErrors().EnableSensitiveDataLogging();

        var helper = new RepositoryHelper(optionsBuilder.Options);
        await helper.Context.Database.EnsureDeletedAsync();
        await helper.Context.Database.EnsureCreatedAsync();
        return helper;
    }

    public IComplaintRepository GetComplaintRepository() => new ComplaintRepository(Context);

    public IOfficeRepository GetOfficeRepository() => new OfficeRepository(Context);

    public void Dispose() => Context.Dispose();

    public async ValueTask DisposeAsync() => await Context.DisposeAsync();
}
