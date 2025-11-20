namespace Test21.Apps.Views;

public class CommunicationSourceDetailsBlade(int communicationSourceId) : ViewBase
{
    public override object? Build()
    {
        var factory = this.UseService<Test21ContextFactory>();
        var blades = this.UseContext<IBladeController>();
        var refreshToken = this.UseRefreshToken();
        var communicationSource = this.UseState<CommunicationSource?>();
        var activityCount = this.UseState<int>();
        var (alertView, showAlert) = this.UseAlert();

        this.UseEffect(async () =>
        {
            var db = factory.CreateDbContext();
            communicationSource.Set(await db.CommunicationSources
                .SingleOrDefaultAsync(e => e.Id == communicationSourceId));
            activityCount.Set(await db.Activities.CountAsync(e => e.CommunicationSourceId == communicationSourceId));
        }, [EffectTrigger.AfterInit(), refreshToken]);

        if (communicationSource.Value == null) return null;

        var communicationSourceValue = communicationSource.Value;

        void OnDelete()
        {
            showAlert("Are you sure you want to delete this communication source?", result =>
            {
                if (result.IsOk())
                {
                    Delete(factory);
                    blades.Pop(refresh: true);
                }
            }, "Delete Communication Source", AlertButtonSet.OkCancel);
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
            .ToTrigger((isOpen) => new CommunicationSourceEditSheet(isOpen, refreshToken, communicationSourceId));

        var detailsCard = new Card(
            content: new
                {
                    communicationSourceValue.Id,
                    communicationSourceValue.Name
                }.ToDetails()
                .RemoveEmpty()
                .Builder(e => e.Id, e => e.CopyToClipboard()),
            footer: Layout.Horizontal().Gap(2).Align(Align.Right)
                    | dropDown
                    | editBtn
        ).Title("Communication Source Details").Width(Size.Units(100));

        var relatedCard = new Card(
            new List(
                new ListItem("Activities", onClick: _ =>
                {
                    blades.Push(this, new CommunicationSourceActivitiesBlade(communicationSourceId), "Activities");
                }, badge: activityCount.Value.ToString("N0"))
            ));

        return new Fragment()
               | (Layout.Vertical() | detailsCard | relatedCard)
               | alertView;
    }

    private void Delete(Test21ContextFactory dbFactory)
    {
        using var db = dbFactory.CreateDbContext();
        var communicationSource = db.CommunicationSources.FirstOrDefault(e => e.Id == communicationSourceId)!;
        db.CommunicationSources.Remove(communicationSource);
        db.SaveChanges();
    }
}