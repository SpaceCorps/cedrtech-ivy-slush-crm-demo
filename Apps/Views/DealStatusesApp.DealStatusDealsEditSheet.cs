namespace Test21.Apps.Views;

public class DealStatusDealsEditSheet(IState<bool> isOpen, RefreshToken refreshToken, int dealId) : ViewBase
{
    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var deal = UseState(() => factory.CreateDbContext().Deals.FirstOrDefault(e => e.Id == dealId)!);

        UseEffect(() =>
        {
            using var db = factory.CreateDbContext();
            deal.Value.UpdatedAt = DateTime.UtcNow;
            db.Deals.Update(deal.Value);
            db.SaveChanges();
            refreshToken.Refresh();
        }, [deal]);

        return deal
            .ToForm()
            .Builder(e => e.Title, e => e.ToTextInput())
            .Builder(e => e.Amount, e => e.ToMoneyInput().Currency("USD"))
            .Builder(e => e.CloseDate, e => e.ToDateInput())
            .Builder(e => e.CustomerId, e => e.ToAsyncSelectInput(QueryCustomers(factory), LookupCustomer(factory), placeholder: "Select Customer"))
            .Builder(e => e.AgentId, e => e.ToAsyncSelectInput(QueryAgents(factory), LookupAgent(factory), placeholder: "Select Agent"))
            .Builder(e => e.DealStatusId, e => e.ToAsyncSelectInput(QueryDealStatuses(factory), LookupDealStatus(factory), placeholder: "Select Deal Status"))
            .Remove(e => e.Id, e => e.CreatedAt, e => e.UpdatedAt)
            .ToSheet(isOpen, "Edit Deal");
    }

    private static AsyncSelectQueryDelegate<int?> QueryCustomers(Test21ContextFactory factory)
    {
        return async query =>
        {
            await using var db = factory.CreateDbContext();
            return (await db.Customers
                    .Where(e => e.Name.Contains(query))
                    .Select(e => new { e.Id, e.Name })
                    .Take(50)
                    .ToArrayAsync())
                .Select(e => new Option<int?>(e.Name, e.Id))
                .ToArray();
        };
    }

    private static AsyncSelectLookupDelegate<int?> LookupCustomer(Test21ContextFactory factory)
    {
        return async id =>
        {
            if (id == null) return null;
            await using var db = factory.CreateDbContext();
            var customer = await db.Customers.FirstOrDefaultAsync(e => e.Id == id);
            if (customer == null) return null;
            return new Option<int?>(customer.Name, customer.Id);
        };
    }

    private static AsyncSelectQueryDelegate<int?> QueryAgents(Test21ContextFactory factory)
    {
        return async query =>
        {
            await using var db = factory.CreateDbContext();
            return (await db.Agents
                    .Where(e => e.FirstName.Contains(query) || e.LastName.Contains(query))
                    .Select(e => new { e.Id, Name = $"{e.FirstName} {e.LastName}" })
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
}