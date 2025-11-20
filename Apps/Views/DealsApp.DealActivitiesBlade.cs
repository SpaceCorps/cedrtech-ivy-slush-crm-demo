namespace Test21.Apps.Views;

public class DealActivitiesBlade(int dealId) : ViewBase
{
    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var refreshToken = this.UseRefreshToken();
        var activities = this.UseState<Activity[]?>();
        var (alertView, showAlert) = this.UseAlert();

        this.UseEffect(async () =>
        {
            await using var db = factory.CreateDbContext();
            activities.Set(await db.Activities
                .Include(a => a.ActivityType)
                .Include(a => a.Agent)
                .Include(a => a.CommunicationSource)
                .Where(a => a.DealId == dealId)
                .ToArrayAsync());
        }, [ EffectTrigger.AfterInit(), refreshToken ]);

        Action OnDelete(int id)
        {
            return () =>
            {
                showAlert("Are you sure you want to delete this activity?", result =>
                {
                    if (result.IsOk())
                    {
                        Delete(factory, id);
                        refreshToken.Refresh();
                    }
                }, "Delete Activity", AlertButtonSet.OkCancel);
            };
        }

        if (activities.Value == null) return null;

        var table = activities.Value.Select(a => new
            {
                ActivityType = a.ActivityType.Name,
                Agent = $"{a.Agent.FirstName} {a.Agent.LastName}",
                CommunicationSource = a.CommunicationSource.Name,
                Notes = a.Notes,
                ActivityDate = a.ActivityDate,
                _ = Layout.Horizontal().Gap(2)
                    | Icons.Ellipsis
                        .ToButton()
                        .Ghost()
                        .WithDropDown(MenuItem.Default("Delete").Icon(Icons.Trash).HandleSelect(OnDelete(a.Id)))
                    | Icons.ChevronRight
                        .ToButton()
                        .Outline()
                        .Tooltip("Edit")
                        .ToTrigger((isOpen) => new DealActivitiesEditSheet(isOpen, refreshToken, a.Id))
            })
            .ToTable()
            .RemoveEmptyColumns();

        var addBtn = new Button("Add Activity").Icon(Icons.Plus).Outline()
            .ToTrigger((isOpen) => new DealActivitiesCreateDialog(isOpen, refreshToken, dealId));

        return new Fragment()
               | BladeHelper.WithHeader(addBtn, table)
               | alertView;
    }

    public void Delete(Test21ContextFactory factory, int activityId)
    {
        using var db = factory.CreateDbContext();
        db.Activities.Remove(db.Activities.Single(a => a.Id == activityId));
        db.SaveChanges();
    }
}