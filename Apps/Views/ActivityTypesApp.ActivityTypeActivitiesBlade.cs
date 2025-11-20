namespace Test21.Apps.Views;

public class ActivityTypeActivitiesBlade(int activityTypeId) : ViewBase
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
                .Include(e => e.Agent)
                .Include(e => e.Deal)
                .Include(e => e.CommunicationSource)
                .Where(e => e.ActivityTypeId == activityTypeId)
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

        var table = activities.Value.Select(e => new
            {
                Agent = $"{e.Agent.FirstName} {e.Agent.LastName}",
                Deal = e.Deal.Title,
                CommunicationSource = e.CommunicationSource.Name,
                ActivityDate = e.ActivityDate,
                Notes = e.Notes,
                _ = Layout.Horizontal().Gap(2)
                    | Icons.Ellipsis
                        .ToButton()
                        .Ghost()
                        .WithDropDown(MenuItem.Default("Delete").Icon(Icons.Trash).HandleSelect(OnDelete(e.Id)))
                    | Icons.ChevronRight
                        .ToButton()
                        .Outline()
                        .Tooltip("Edit")
                        .ToTrigger((isOpen) => new ActivityTypeActivitiesEditSheet(isOpen, refreshToken, e.Id))
            })
            .ToTable()
            .RemoveEmptyColumns();

        var addBtn = new Button("Add Activity").Icon(Icons.Plus).Outline()
            .ToTrigger((isOpen) => new ActivityTypeActivitiesCreateDialog(isOpen, refreshToken, activityTypeId));

        return new Fragment()
               | BladeHelper.WithHeader(addBtn, table)
               | alertView;
    }

    public void Delete(Test21ContextFactory factory, int activityId)
    {
        using var db = factory.CreateDbContext();
        db.Activities.Remove(db.Activities.Single(e => e.Id == activityId));
        db.SaveChanges();
    }
}