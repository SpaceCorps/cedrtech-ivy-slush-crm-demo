namespace Test21.Apps.Views;

public class ActivityDetailsBlade(int activityId) : ViewBase
{
    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var blades = UseContext<IBladeController>();
        var refreshToken = this.UseRefreshToken();
        var activity = UseState<Activity?>(() => null!);
        var (alertView, showAlert) = this.UseAlert();

        UseEffect(async () =>
        {
            var db = factory.CreateDbContext();
            activity.Set(await db.Activities
                .Include(e => e.ActivityType)
                .Include(e => e.Agent)
                .Include(e => e.CommunicationSource)
                .Include(e => e.Deal)
                .SingleOrDefaultAsync(e => e.Id == activityId));
        }, [EffectTrigger.AfterInit(), refreshToken]);

        if (activity.Value == null) return null;

        var activityValue = activity.Value;

        var onDelete = () =>
        {
            showAlert("Are you sure you want to delete this activity?", result =>
            {
                if (result.IsOk())
                {
                    Delete(factory);
                    blades.Pop(refresh: true);
                }
            }, "Delete Activity", AlertButtonSet.OkCancel);
        };

        var dropDown = Icons.Ellipsis
            .ToButton()
            .Ghost()
            .WithDropDown(
                MenuItem.Default("Delete").Icon(Icons.Trash).HandleSelect(onDelete)
            );

        var editBtn = new Button("Edit")
            .Variant(ButtonVariant.Outline)
            .Icon(Icons.Pencil)
            .Width(Size.Grow())
            .ToTrigger((isOpen) => new ActivityEditSheet(isOpen, refreshToken, activityId));

        var detailsCard = new Card(
            content: new
                {
                    Id = activityValue.Id,
                    Deal = activityValue.Deal.Title,
                    Agent = $"{activityValue.Agent.FirstName} {activityValue.Agent.LastName}",
                    ActivityType = activityValue.ActivityType.Name,
                    CommunicationSource = activityValue.CommunicationSource.Name,
                    Notes = activityValue.Notes,
                    ActivityDate = activityValue.ActivityDate
                }
                .ToDetails()
                .MultiLine(e => e.Notes)
                .RemoveEmpty()
                .Builder(e => e.Id, e => e.CopyToClipboard()),
            footer: Layout.Horizontal().Gap(2).Align(Align.Right)
                    | dropDown
                    | editBtn
        ).Title("Activity Details").Width(Size.Units(100));

        return new Fragment()
               | (Layout.Vertical() | detailsCard)
               | alertView;
    }

    private void Delete(Test21ContextFactory dbFactory)
    {
        using var db = dbFactory.CreateDbContext();
        var activity = db.Activities.FirstOrDefault(e => e.Id == activityId)!;
        db.Activities.Remove(activity);
        db.SaveChanges();
    }
}