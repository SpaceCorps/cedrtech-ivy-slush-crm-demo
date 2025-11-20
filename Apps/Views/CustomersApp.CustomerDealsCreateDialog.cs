namespace Test21.Apps.Views;

public class CustomerDealsCreateDialog(IState<bool> isOpen, RefreshToken refreshToken, int customerId) : ViewBase
{
    private record DealCreateRequest
    {
        [Required]
        public string Title { get; init; } = "";

        [Required]
        public decimal? Amount { get; init; } = null;

        [Required]
        public DateTime? CloseDate { get; init; } = null;

        [Required]
        public int? DealStatusId { get; init; } = null;

        public int? AgentId { get; init; } = null;
    }

    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var deal = UseState(() => new DealCreateRequest());

        UseEffect(() =>
        {
            var dealId = CreateDeal(factory, deal.Value);
            refreshToken.Refresh(dealId);
        }, [deal]);

        return deal
            .ToForm()
            .Builder(e => e.DealStatusId, e => e.ToAsyncSelectInput(QueryDealStatuses(factory), LookupDealStatus(factory), placeholder: "Select Deal Status"))
            .Builder(e => e.AgentId, e => e.ToAsyncSelectInput(QueryAgents(factory), LookupAgent(factory), placeholder: "Select Agent"))
            .ToDialog(isOpen, title: "Create Deal", submitTitle: "Create");
    }

    private int CreateDeal(Test21ContextFactory factory, DealCreateRequest request)
    {
        using var db = factory.CreateDbContext();

        var deal = new Deal
        {
            CustomerId = customerId,
            Title = request.Title,
            Amount = request.Amount,
            CloseDate = request.CloseDate,
            DealStatusId = request.DealStatusId!.Value,
            AgentId = request.AgentId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        db.Deals.Add(deal);
        db.SaveChanges();

        return deal.Id;
    }

    private static AsyncSelectQueryDelegate<int?> QueryDealStatuses(Test21ContextFactory factory)
    {
        return async query =>
        {
            await using var db = factory.CreateDbContext();
            return (await db.DealStatuses
                    .Where(e => e.Name.Contains(query))
                    .Select(e => new { e.Id, e.Name })
                    .Take(50)
                    .ToArrayAsync())
                .Select(e => new Option<int?>(e.Name, e.Id))
                .ToArray();
        };
    }

    private static AsyncSelectLookupDelegate<int?> LookupDealStatus(Test21ContextFactory factory)
    {
        return async id =>
        {
            if (id == null) return null;
            await using var db = factory.CreateDbContext();
            var dealStatus = await db.DealStatuses.FirstOrDefaultAsync(e => e.Id == id);
            if (dealStatus == null) return null;
            return new Option<int?>(dealStatus.Name, dealStatus.Id);
        };
    }

    private static AsyncSelectQueryDelegate<int?> QueryAgents(Test21ContextFactory factory)
    {
        return async query =>
        {
            await using var db = factory.CreateDbContext();
            return (await db.Agents
                    .Where(e => e.FirstName.Contains(query) || e.LastName.Contains(query))
                    .Select(e => new { e.Id, Name = e.FirstName + " " + e.LastName })
                    .Take(50)
                    .ToArrayAsync())
                .Select(e => new Option<int?>(e.Name, e.Id))
                .ToArray();
        };
    }

    private static AsyncSelectLookupDelegate<int?> LookupAgent(Test21ContextFactory factory)
    {
        return async id =>
        {
            if (id == null) return null;
            await using var db = factory.CreateDbContext();
            var agent = await db.Agents.FirstOrDefaultAsync(e => e.Id == id);
            if (agent == null) return null;
            return new Option<int?>(agent.FirstName + " " + agent.LastName, agent.Id);
        };
    }
}