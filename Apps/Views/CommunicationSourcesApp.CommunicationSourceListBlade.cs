namespace Test21.Apps.Views;

public class CommunicationSourceListBlade : ViewBase
{
    private record CommunicationSourceListRecord(int Id, string Name);

    public override object? Build()
    {
        var blades = UseContext<IBladeController>();
        var factory = UseService<Test21ContextFactory>();
        var refreshToken = this.UseRefreshToken();

        UseEffect(() =>
        {
            if (refreshToken.ReturnValue is int communicationSourceId)
            {
                blades.Pop(this, true);
                blades.Push(this, new CommunicationSourceDetailsBlade(communicationSourceId));
            }
        }, [refreshToken]);

        var onItemClicked = new Action<Event<ListItem>>(e =>
        {
            var communicationSource = (CommunicationSourceListRecord)e.Sender.Tag!;
            blades.Push(this, new CommunicationSourceDetailsBlade(communicationSource.Id), communicationSource.Name);
        });

        ListItem CreateItem(CommunicationSourceListRecord record) =>
            new(title: record.Name, onClick: onItemClicked, tag: record);

        var createBtn = Icons.Plus.ToButton(_ =>
        {
            blades.Pop(this);
        }).Ghost().Tooltip("Create Communication Source").ToTrigger((isOpen) => new CommunicationSourceCreateDialog(isOpen, refreshToken));

        return new FilteredListView<CommunicationSourceListRecord>(
            fetchRecords: (filter) => FetchCommunicationSources(factory, filter),
            createItem: CreateItem,
            toolButtons: createBtn,
            onFilterChanged: _ =>
            {
                blades.Pop(this);
            }
        );
    }

    private async Task<CommunicationSourceListRecord[]> FetchCommunicationSources(Test21ContextFactory factory, string filter)
    {
        await using var db = factory.CreateDbContext();

        var linq = db.CommunicationSources.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            filter = filter.Trim();
            linq = linq.Where(e => e.Name.Contains(filter));
        }

        return await linq
            .OrderByDescending(e => e.CreatedAt)
            .Take(50)
            .Select(e => new CommunicationSourceListRecord(e.Id, e.Name))
            .ToArrayAsync();
    }
}