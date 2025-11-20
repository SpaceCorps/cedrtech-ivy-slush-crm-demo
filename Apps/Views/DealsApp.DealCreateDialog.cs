namespace Test21.Apps.Views;

public class DealCreateDialog(IState<bool> isOpen, RefreshToken refreshToken) : ViewBase
{
    private record DealCreateRequest
    {
        [Required]
        public string Title { get; init; } = "";

        [Required]
        public int CustomerId { get; init; }

        public int? AgentId { get; init; }

        [Required]
        public int DealStatusId { get; init; }

        public decimal? Amount { get; init; }

        public DateTime? CloseDate { get; init; }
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
            .Builder(e => e.CustomerId, e => e.ToAsyncSelectInput(QueryCustomers(factory), LookupCustomer(factory), placeholder: "Select Customer"))
            .Builder(e => e.AgentId, e => e.ToAsyncSelectInput(QueryAgents(factory), LookupAgent(factory), placeholder: "Select Agent"))
            .Builder(e => e.DealStatusId, e => e.ToAsyncSelectInput(QueryDealStatuses(factory), LookupDealStatus(factory), placeholder: "Select Deal Status"))
            .Builder(e => e.Amount, e => e.ToMoneyInput().Currency("USD"))
            .Builder(e => e.CloseDate, e => e.ToDateInput())
            .ToDialog(isOpen, title: "Create Deal", submitTitle: "Create");
    }

    private int CreateDeal(Test21ContextFactory factory, DealCreateRequest request)
    {
        using var db = factory.CreateDbContext();

        var deal = new Deal
        {
            Title = request.Title,
            CustomerId = request.CustomerId,
            AgentId = request.AgentId,
            DealStatusId = request.DealStatusId,
            Amount = request.Amount,
            CloseDate = request.CloseDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        db.Deals.Add(deal);
        db.SaveChanges();

        return deal.Id;
    }

    private static AsyncSelectQueryDelegate<int> QueryCustomers(Test21ContextFactory factory)
    {
        return async query =>
        {
            await using var db = factory.CreateDbContext();
            return (await db.Customers
                    .Where(e => e.Name.Contains(query))
                    .Select(e => new { e.Id, e.Name })
                    .Take(50)
                    .ToArrayAsync())
                .Select(e => new Option<int>(e.Name, e.Id))
                .ToArray();
        };
    }

    private static AsyncSelectLookupDelegate<int> LookupCustomer(Test21ContextFactory factory)
    {
        return async id =>
        {
            await using var db = factory.CreateDbContext();
            var customer = await db.Customers.FirstOrDefaultAsync(e => e.Id == id);
            if (customer == null) return null;
            return new Option<int>(customer.Name, customer.Id);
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

    private static AsyncSelectQueryDelegate<int> QueryDealStatuses(Test21ContextFactory factory)
    {
        return async query =>
        {
            await using var db = factory.CreateDbContext();
            return (await db.DealStatuses
                    .Where(e => e.Name.Contains(query))
                    .Select(e => new { e.Id, e.Name })
                    .Take(50)
                    .ToArrayAsync())
                .Select(e => new Option<int>(e.Name, e.Id))
                .ToArray();
        };
    }

    private static AsyncSelectLookupDelegate<int> LookupDealStatus(Test21ContextFactory factory)
    {
        return async id =>
        {
            await using var db = factory.CreateDbContext();
            var status = await db.DealStatuses.FirstOrDefaultAsync(e => e.Id == id);
            if (status == null) return null;
            return new Option<int>(status.Name, status.Id);
        };
    }
}