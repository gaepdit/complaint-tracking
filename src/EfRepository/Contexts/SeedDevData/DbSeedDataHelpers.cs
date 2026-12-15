using Cts.TestData;
using Cts.TestData.Identity;

namespace Cts.EfRepository.Contexts.SeedDevData;

public static class DbSeedDataHelpers
{
    public static async Task SeedAllDataAsync(this AppDbContext context, CancellationToken token = default)
    {
        ClearAllStaticData();
        await SeedActionTypeData(context, token).ConfigureAwait(false);
        await SeedConcernData(context, token).ConfigureAwait(false);
        await SeedOfficeData(context, token).ConfigureAwait(false);
        await SeedIdentityData(context, token).ConfigureAwait(false);
        await SeedComplaintData(context, token).ConfigureAwait(false);
    }

    private static void ClearAllStaticData()
    {
        ActionTypeData.ClearData();
        AttachmentData.ClearData();
        ComplaintActionData.ClearData();
        ComplaintData.ClearData();
        ComplaintTransitionData.ClearData();
        ConcernData.ClearData();
        OfficeData.ClearData();
        UserData.ClearData();
    }

    private static async Task SeedActionTypeData(AppDbContext context, CancellationToken token)
    {
        if (await context.ActionTypes.AnyAsync(token).ConfigureAwait(false)) return;
        context.ActionTypes.AddRange(ActionTypeData.GetActionTypes);
        await context.SaveChangesAsync(token).ConfigureAwait(false);
    }

    private static async Task SeedComplaintData(AppDbContext context, CancellationToken token)
    {
        if (await context.Complaints.AnyAsync(token).ConfigureAwait(false)) return;

        if (context.Database.ProviderName == AppDbContext.SqlServerProvider)
        {
            await context.Database.BeginTransactionAsync(token).ConfigureAwait(false);
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Complaints ON", token).ConfigureAwait(false);
        }

        context.Complaints.AddRange(ComplaintData.GetComplaints);
        await context.SaveChangesAsync(token).ConfigureAwait(false);

        if (context.Database.ProviderName == AppDbContext.SqlServerProvider)
        {
            await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT Complaints OFF", token)
                .ConfigureAwait(false);
            await context.Database.CommitTransactionAsync(token).ConfigureAwait(false);
        }

        if (!await context.Attachments.AnyAsync(token).ConfigureAwait(false))
            context.Attachments.AddRange(AttachmentData.GetAttachments);
        if (!await context.ComplaintActions.AnyAsync(token).ConfigureAwait(false))
            context.ComplaintActions.AddRange(ComplaintActionData.GetComplaintActions);
        if (!await context.ComplaintTransitions.AnyAsync(token).ConfigureAwait(false))
            context.ComplaintTransitions.AddRange(ComplaintTransitionData.GetComplaintTransitions);

        await context.SaveChangesAsync(token).ConfigureAwait(false);
    }

    private static async Task SeedConcernData(AppDbContext context, CancellationToken token)
    {
        if (await context.Concerns.AnyAsync(token).ConfigureAwait(false)) return;
        context.Concerns.AddRange(ConcernData.GetConcerns);
        await context.SaveChangesAsync(token).ConfigureAwait(false);
    }

    private static async Task SeedOfficeData(AppDbContext context, CancellationToken token)
    {
        if (await context.Offices.AnyAsync(token).ConfigureAwait(false)) return;
        context.Offices.AddRange(OfficeData.GetOffices);
        await context.SaveChangesAsync(token).ConfigureAwait(false);
    }

    private static async Task SeedIdentityData(AppDbContext context, CancellationToken token)
    {
        // Seed Users
        var users = UserData.GetUsers.ToList();
        if (!await context.Users.AnyAsync(token).ConfigureAwait(false)) context.Users.AddRange(users);

        // Seed Roles
        var roles = UserData.GetRoles.ToList();
        if (!await context.Roles.AnyAsync(token).ConfigureAwait(false)) context.Roles.AddRange(roles);

        // Seed Office Assignor data
        var offices = await context.Offices.ToListAsync(token).ConfigureAwait(false);
        offices[0].Assignor = users[0];
        offices[1].Assignor = users[1];
        offices[2].Assignor = users[2];
        offices[3].Assignor = users[0];

        await context.SaveChangesAsync(token).ConfigureAwait(false);
    }
}
