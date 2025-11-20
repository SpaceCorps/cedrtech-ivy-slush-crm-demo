namespace Test21.Apps.Views;

public class ActivityListBlade : ViewBase
{
    private record ActivityListRecord(int Id, string Notes, string ActivityTypeName, string AgentName, string DealTitle, string CommunicationSourceName, DateTime ActivityDate);

    public override object? Build()
    {
        var blades = UseContext<IBladeController>();
        var factory = UseService<Test21ContextFactory>();
        var refreshToken = this.UseRefreshToken();

        UseEffect(() =>
        {
            if (refreshToken.ReturnValue is int activityId)
            {
                blades.Pop(this, true);
                blades.Push(this, new ActivityDetailsBlade(activityId));
            }
        }, [refreshToken]);

        var onItemClicked = new Action<Event<ListItem>>(e =>
        {
            var activity = (ActivityListRecord)e.Sender.Tag!;
            blades.Push(this, new ActivityDetailsBlade(activity.Id), activity.Notes ?? "Activity Details");
        });

        ListItem CreateItem(ActivityListRecord record) =>
            new(title: record.Notes ?? "No Notes", subtitle: $"{record.ActivityTypeName} - {record.AgentName}", onClick: onItemClicked, tag: record);

        var createBtn = Icons.Plus.ToButton(_ =>
        {
            blades.Pop(this);
        }).Ghost().Tooltip("Create Activity").ToTrigger((isOpen) => new ActivityCreateDialog(isOpen, refreshToken));

        return new FilteredListView<ActivityListRecord>(
            fetchRecords: (filter) => FetchActivities(factory, filter),
            createItem: CreateItem,
            toolButtons: createBtn,
            onFilterChanged: _ =>
            {
                blades.Pop(this);
            }
        );
    }

    private async Task<ActivityListRecord[]> FetchActivities(Test21ContextFactory factory, string filter)
    {
        await using var db = factory.CreateDbContext();

        var query = db.Activities
            .Include(a => a.ActivityType)
            .Include(a => a.Agent)
            .Include(a => a.Deal)
            .Include(a => a.CommunicationSource)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            filter = filter.Trim();
            query = query.Where(a =>
                (a.Notes != null && a.Notes.Contains(filter)) ||
                a.ActivityType.Name.Contains(filter) ||
                a.Agent.FirstName.Contains(filter) ||
                a.Agent.LastName.Contains(filter) ||
                a.Deal.Title.Contains(filter) ||
                a.CommunicationSource.Name.Contains(filter));
        }

        return await query
            .OrderByDescending(a => a.ActivityDate)
            .Take(50)
            .Select(a => new ActivityListRecord(
                a.Id,
                a.Notes,
                a.ActivityType.Name,
                $"{a.Agent.FirstName} {a.Agent.LastName}",
                a.Deal.Title,
                a.CommunicationSource.Name,
                a.ActivityDate))
            .ToArrayAsync();
    }
}