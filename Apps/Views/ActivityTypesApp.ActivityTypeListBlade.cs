namespace Test21.Apps.Views;

public class ActivityTypeListBlade : ViewBase
{
    private record ActivityTypeRecord(int Id, string Name);

    public override object? Build()
    {
        var blades = UseContext<IBladeController>();
        var factory = UseService<Test21ContextFactory>();
        var refreshToken = this.UseRefreshToken();

        UseEffect(() =>
        {
            if (refreshToken.ReturnValue is int activityTypeId)
            {
                blades.Pop(this, true);
                blades.Push(this, new ActivityTypeDetailsBlade(activityTypeId));
            }
        }, [refreshToken]);

        var onItemClicked = new Action<Event<ListItem>>(e =>
        {
            var activityType = (ActivityTypeRecord)e.Sender.Tag!;
            blades.Push(this, new ActivityTypeDetailsBlade(activityType.Id), activityType.Name);
        });

        ListItem CreateItem(ActivityTypeRecord record) =>
            new(title: record.Name, subtitle: null, onClick: onItemClicked, tag: record);

        var createBtn = Icons.Plus.ToButton(_ =>
        {
            blades.Pop(this);
        }).Ghost().Tooltip("Create Activity Type").ToTrigger((isOpen) => new ActivityTypeCreateDialog(isOpen, refreshToken));

        return new FilteredListView<ActivityTypeRecord>(
            fetchRecords: (filter) => FetchActivityTypes(factory, filter),
            createItem: CreateItem,
            toolButtons: createBtn,
            onFilterChanged: _ =>
            {
                blades.Pop(this);
            }
        );
    }

    private async Task<ActivityTypeRecord[]> FetchActivityTypes(Test21ContextFactory factory, string filter)
    {
        await using var db = factory.CreateDbContext();

        var linq = db.ActivityTypes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            filter = filter.Trim();
            linq = linq.Where(e => e.Name.Contains(filter));
        }

        return await linq
            .OrderByDescending(e => e.CreatedAt)
            .Take(50)
            .Select(e => new ActivityTypeRecord(e.Id, e.Name))
            .ToArrayAsync();
    }
}