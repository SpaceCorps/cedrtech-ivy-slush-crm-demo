namespace Test21.Apps.Views;

public class DealStatusListBlade : ViewBase
{
    private record DealStatusRecord(int Id, string Name);

    public override object? Build()
    {
        var blades = UseContext<IBladeController>();
        var factory = UseService<Test21ContextFactory>();
        var refreshToken = this.UseRefreshToken();

        UseEffect(() =>
        {
            if (refreshToken.ReturnValue is int dealStatusId)
            {
                blades.Pop(this, true);
                blades.Push(this, new DealStatusDetailsBlade(dealStatusId));
            }
        }, [refreshToken]);

        var onItemClicked = new Action<Event<ListItem>>(e =>
        {
            var dealStatus = (DealStatusRecord)e.Sender.Tag!;
            blades.Push(this, new DealStatusDetailsBlade(dealStatus.Id), dealStatus.Name);
        });

        ListItem CreateItem(DealStatusRecord record) =>
            new(title: record.Name, subtitle: null, onClick: onItemClicked, tag: record);

        var createBtn = Icons.Plus.ToButton(_ =>
        {
            blades.Pop(this);
        }).Ghost().Tooltip("Create Deal Status").ToTrigger((isOpen) => new DealStatusCreateDialog(isOpen, refreshToken));

        return new FilteredListView<DealStatusRecord>(
            fetchRecords: (filter) => FetchDealStatuses(factory, filter),
            createItem: CreateItem,
            toolButtons: createBtn,
            onFilterChanged: _ =>
            {
                blades.Pop(this);
            }
        );
    }

    private async Task<DealStatusRecord[]> FetchDealStatuses(Test21ContextFactory factory, string filter)
    {
        await using var db = factory.CreateDbContext();

        var linq = db.DealStatuses.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            filter = filter.Trim();
            linq = linq.Where(e => e.Name.Contains(filter));
        }

        return await linq
            .OrderByDescending(e => e.CreatedAt)
            .Take(50)
            .Select(e => new DealStatusRecord(e.Id, e.Name))
            .ToArrayAsync();
    }
}