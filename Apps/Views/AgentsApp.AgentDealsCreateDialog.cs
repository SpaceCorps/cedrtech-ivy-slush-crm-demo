namespace Test21.Apps.Views;

public class AgentDealsCreateDialog(IState<bool> isOpen, RefreshToken refreshToken, int? agentId) : ViewBase
{
    private record DealCreateRequest
    {
        [Required]
        public string Title { get; init; } = "";

        [Required]
        public decimal Amount { get; init; }

        [Required]
        public DateTime CloseDate { get; init; }

        [Required]
        public int CustomerId { get; init; }

        [Required]
        public int DealStatusId { get; init; }
    }

    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var deal = UseState(() => new DealCreateRequest());

        UseEffect(() =>
        {
            if (agentId.HasValue)
            {
                var dealId = CreateDeal(factory, deal.Value, agentId.Value);
                refreshToken.Refresh(dealId);
            }
        }, [deal]);

        return deal
            .ToForm()
            .Builder(e => e.CustomerId, e => e.ToAsyncSelectInput(QueryCustomers(factory), LookupCustomer(factory), placeholder: "Select Customer"))
            .Builder(e => e.DealStatusId, e => e.ToAsyncSelectInput(QueryDealStatuses(factory), LookupDealStatus(factory), placeholder: "Select Deal Status"))
            .Builder(e => e.CloseDate, e => e.ToDateInput())
            .Builder(e => e.Amount, e => e.ToMoneyInput().Currency("USD"))
            .ToDialog(isOpen, title: "Create Deal", submitTitle: "Create");
    }

    private int CreateDeal(Test21ContextFactory factory, DealCreateRequest request, int agentId)
    {
        using var db = factory.CreateDbContext();

        var deal = new Deal
        {
            Title = request.Title,
            Amount = request.Amount,
            CloseDate = request.CloseDate,
            CustomerId = request.CustomerId,
            DealStatusId = request.DealStatusId,
            AgentId = agentId,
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
            var dealStatus = await db.DealStatuses.FirstOrDefaultAsync(e => e.Id == id);
            if (dealStatus == null) return null;
            return new Option<int>(dealStatus.Name, dealStatus.Id);
        };
    }
}