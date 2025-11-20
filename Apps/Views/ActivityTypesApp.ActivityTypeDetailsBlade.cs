namespace Test21.Apps.Views;

public class ActivityTypeDetailsBlade(int activityTypeId) : ViewBase
{
    public override object? Build()
    {
        var factory = this.UseService<Test21ContextFactory>();
        var blades = this.UseContext<IBladeController>();
        var refreshToken = this.UseRefreshToken();
        var activityType = this.UseState<ActivityType?>();
        var activityCount = this.UseState<int>();
        var (alertView, showAlert) = this.UseAlert();

        this.UseEffect(async () =>
        {
            var db = factory.CreateDbContext();
            activityType.Set(await db.ActivityTypes
                .Include(e => e.Activities)
                .SingleOrDefaultAsync(e => e.Id == activityTypeId));
            activityCount.Set(await db.Activities.CountAsync(e => e.ActivityTypeId == activityTypeId));
        }, [EffectTrigger.AfterInit(), refreshToken]);

        if (activityType.Value == null) return null;

        var activityTypeValue = activityType.Value;

        void OnDelete()
        {
            showAlert("Are you sure you want to delete this activity type?", result =>
            {
                if (result.IsOk())
                {
                    Delete(factory);
                    blades.Pop(refresh: true);
                }
            }, "Delete Activity Type", AlertButtonSet.OkCancel);
        };

        var dropDown = Icons.Ellipsis
            .ToButton()
            .Ghost()
            .WithDropDown(
                MenuItem.Default("Delete").Icon(Icons.Trash).HandleSelect(OnDelete)
            );

        var editBtn = new Button("Edit")
            .Outline()
            .Icon(Icons.Pencil)
            .ToTrigger((isOpen) => new ActivityTypeEditSheet(isOpen, refreshToken, activityTypeId));

        var detailsCard = new Card(
            content: new
                {
                    activityTypeValue.Id,
                    activityTypeValue.Name
                }.ToDetails()
                .RemoveEmpty()
                .Builder(e => e.Id, e => e.CopyToClipboard()),
            footer: Layout.Horizontal().Gap(2).Align(Align.Right)
                    | dropDown
                    | editBtn
        ).Title("Activity Type Details").Width(Size.Units(100));

        var relatedCard = new Card(
            new List(
                new ListItem("Activities", onClick: _ =>
                {
                    blades.Push(this, new ActivityTypeActivitiesBlade(activityTypeId), "Activities");
                }, badge: activityCount.Value.ToString("N0"))
            ));

        return new Fragment()
               | (Layout.Vertical() | detailsCard | relatedCard)
               | alertView;
    }

    private void Delete(Test21ContextFactory dbFactory)
    {
        using var db = dbFactory.CreateDbContext();
        var activityType = db.ActivityTypes.FirstOrDefault(e => e.Id == activityTypeId)!;
        db.ActivityTypes.Remove(activityType);
        db.SaveChanges();
    }
}