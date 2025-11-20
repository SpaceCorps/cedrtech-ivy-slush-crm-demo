namespace Test21.Apps.Views;

public class DealListBlade : ViewBase
{
    private record DealListRecord(int Id, string Title, string CustomerName, string? AgentName, string DealStatusName, decimal? Amount);

    public override object? Build()
    {
        var blades = UseContext<IBladeController>();
        var factory = UseService<Test21ContextFactory>();
        var refreshToken = this.UseRefreshToken();

        UseEffect(() =>
        {
            if (refreshToken.ReturnValue is int dealId)
            {
                blades.Pop(this, true);
                blades.Push(this, new DealDetailsBlade(dealId));
            }
        }, [refreshToken]);

        var onItemClicked = new Action<Event<ListItem>>(e =>
        {
            var deal = (DealListRecord)e.Sender.Tag!;
            blades.Push(this, new DealDetailsBlade(deal.Id), deal.Title);
        });

        ListItem CreateItem(DealListRecord record) =>
            new(title: record.Title, subtitle: $"{record.CustomerName} - {record.DealStatusName}", onClick: onItemClicked, tag: record);

        var createBtn = Icons.Plus.ToButton(_ =>
        {
            blades.Pop(this);
        }).Ghost().Tooltip("Create Deal").ToTrigger((isOpen) => new DealCreateDialog(isOpen, refreshToken));

        return new FilteredListView<DealListRecord>(
            fetchRecords: (filter) => FetchDeals(factory, filter),
            createItem: CreateItem,
            toolButtons: createBtn,
            onFilterChanged: _ =>
            {
                blades.Pop(this);
            }
        );
    }

    private async Task<DealListRecord[]> FetchDeals(Test21ContextFactory factory, string filter)
    {
        await using var db = factory.CreateDbContext();

        var linq = db.Deals
            .Include(d => d.Customer)
            .Include(d => d.Agent)
            .Include(d => d.DealStatus)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            filter = filter.Trim();
            linq = linq.Where(d => d.Title.Contains(filter) || d.Customer.Name.Contains(filter) || (d.Agent != null && (d.Agent.FirstName.Contains(filter) || d.Agent.LastName.Contains(filter))));
        }

        return await linq
            .OrderByDescending(d => d.CreatedAt)
            .Take(50)
            .Select(d => new DealListRecord(
                d.Id,
                d.Title,
                d.Customer.Name,
                d.Agent != null ? $"{d.Agent.FirstName} {d.Agent.LastName}" : null,
                d.DealStatus.Name,
                d.Amount
            ))
            .ToArrayAsync();
    }
}