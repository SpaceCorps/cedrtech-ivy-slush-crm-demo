namespace Test21.Apps.Views;

public class AgentListBlade : ViewBase
{
    private record AgentListRecord(int Id, string Name, string Email);

    public override object? Build()
    {
        var blades = UseContext<IBladeController>();
        var factory = UseService<Test21ContextFactory>();
        var refreshToken = this.UseRefreshToken();

        UseEffect(() =>
        {
            if (refreshToken.ReturnValue is int agentId)
            {
                blades.Pop(this, true);
                blades.Push(this, new AgentDetailsBlade(agentId));
            }
        }, [refreshToken]);

        var onItemClicked = new Action<Event<ListItem>>(e =>
        {
            var agent = (AgentListRecord)e.Sender.Tag!;
            blades.Push(this, new AgentDetailsBlade(agent.Id), agent.Name);
        });

        ListItem CreateItem(AgentListRecord record) =>
            new(title: record.Name, subtitle: record.Email, onClick: onItemClicked, tag: record);

        var createBtn = Icons.Plus.ToButton(_ =>
        {
            blades.Pop(this);
        }).Ghost().Tooltip("Create Agent").ToTrigger((isOpen) => new AgentCreateDialog(isOpen, refreshToken));

        return new FilteredListView<AgentListRecord>(
            fetchRecords: (filter) => FetchAgents(factory, filter),
            createItem: CreateItem,
            toolButtons: createBtn,
            onFilterChanged: _ =>
            {
                blades.Pop(this);
            }
        );
    }

    private async Task<AgentListRecord[]> FetchAgents(Test21ContextFactory factory, string filter)
    {
        await using var db = factory.CreateDbContext();

        var linq = db.Agents.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            filter = filter.Trim();
            linq = linq.Where(e => e.FirstName.Contains(filter) || e.LastName.Contains(filter) || e.Email.Contains(filter));
        }

        return await linq
            .OrderByDescending(e => e.CreatedAt)
            .Take(50)
            .Select(e => new AgentListRecord(e.Id, $"{e.FirstName} {e.LastName}", e.Email))
            .ToArrayAsync();
    }
}