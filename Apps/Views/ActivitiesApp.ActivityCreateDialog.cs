namespace Test21.Apps.Views;

public class ActivityCreateDialog(IState<bool> isOpen, RefreshToken refreshToken) : ViewBase
{
    private record ActivityCreateRequest
    {
        [Required]
        public int DealId { get; init; }

        [Required]
        public int AgentId { get; init; }

        [Required]
        public int ActivityTypeId { get; init; }

        [Required]
        public int CommunicationSourceId { get; init; }

        public string? Notes { get; init; }

        [Required]
        public DateTime ActivityDate { get; init; }
    }

    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var activity = UseState(() => new ActivityCreateRequest());

        UseEffect(() =>
        {
            var activityId = CreateActivity(factory, activity.Value);
            refreshToken.Refresh(activityId);
        }, [activity]);

        return activity
            .ToForm()
            .Builder(e => e.DealId, e => e.ToAsyncSelectInput(QueryDeals(factory), LookupDeal(factory), placeholder: "Select Deal"))
            .Builder(e => e.AgentId, e => e.ToAsyncSelectInput(QueryAgents(factory), LookupAgent(factory), placeholder: "Select Agent"))
            .Builder(e => e.ActivityTypeId, e => e.ToAsyncSelectInput(QueryActivityTypes(factory), LookupActivityType(factory), placeholder: "Select Activity Type"))
            .Builder(e => e.CommunicationSourceId, e => e.ToAsyncSelectInput(QueryCommunicationSources(factory), LookupCommunicationSource(factory), placeholder: "Select Communication Source"))
            .Builder(e => e.Notes, e => e.ToTextAreaInput())
            .Builder(e => e.ActivityDate, e => e.ToDateTimeInput())
            .ToDialog(isOpen, title: "Create Activity", submitTitle: "Create");
    }

    private int CreateActivity(Test21ContextFactory factory, ActivityCreateRequest request)
    {
        using var db = factory.CreateDbContext();

        var activity = new Activity
        {
            DealId = request.DealId,
            AgentId = request.AgentId,
            ActivityTypeId = request.ActivityTypeId,
            CommunicationSourceId = request.CommunicationSourceId,
            Notes = request.Notes,
            ActivityDate = request.ActivityDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        db.Activities.Add(activity);
        db.SaveChanges();

        return activity.Id;
    }

    private static AsyncSelectQueryDelegate<int> QueryDeals(Test21ContextFactory factory)
    {
        return async query =>
        {
            await using var db = factory.CreateDbContext();
            return (await db.Deals
                    .Where(e => e.Title.Contains(query))
                    .Select(e => new { e.Id, e.Title })
                    .Take(50)
                    .ToArrayAsync())
                .Select(e => new Option<int>(e.Title, e.Id))
                .ToArray();
        };
    }

    private static AsyncSelectLookupDelegate<int> LookupDeal(Test21ContextFactory factory)
    {
        return async id =>
        {
            await using var db = factory.CreateDbContext();
            var deal = await db.Deals.FirstOrDefaultAsync(e => e.Id == id);
            if (deal == null) return null;
            return new Option<int>(deal.Title, deal.Id);
        };
    }

    private static AsyncSelectQueryDelegate<int> QueryAgents(Test21ContextFactory factory)
    {
        return async query =>
        {
            await using var db = factory.CreateDbContext();
            return (await db.Agents
                    .Where(e => e.FirstName.Contains(query) || e.LastName.Contains(query))
                    .Select(e => new { e.Id, Name = $"{e.FirstName} {e.LastName}" })
                    .Take(50)
                    .ToArrayAsync())
                .Select(e => new Option<int>(e.Name, e.Id))
                .ToArray();
        };
    }

    private static AsyncSelectLookupDelegate<int> LookupAgent(Test21ContextFactory factory)
    {
        return async id =>
        {
            await using var db = factory.CreateDbContext();
            var agent = await db.Agents.FirstOrDefaultAsync(e => e.Id == id);
            if (agent == null) return null;
            return new Option<int>($"{agent.FirstName} {agent.LastName}", agent.Id);
        };
    }

    private static AsyncSelectQueryDelegate<int> QueryActivityTypes(Test21ContextFactory factory)
    {
        return async query =>
        {
            await using var db = factory.CreateDbContext();
            return (await db.ActivityTypes
                    .Where(e => e.Name.Contains(query))
                    .Select(e => new { e.Id, e.Name })
                    .Take(50)
                    .ToArrayAsync())
                .Select(e => new Option<int>(e.Name, e.Id))
                .ToArray();
        };
    }

    private static AsyncSelectLookupDelegate<int> LookupActivityType(Test21ContextFactory factory)
    {
        return async id =>
        {
            await using var db = factory.CreateDbContext();
            var activityType = await db.ActivityTypes.FirstOrDefaultAsync(e => e.Id == id);
            if (activityType == null) return null;
            return new Option<int>(activityType.Name, activityType.Id);
        };
    }

    private static AsyncSelectQueryDelegate<int> QueryCommunicationSources(Test21ContextFactory factory)
    {
        return async query =>
        {
            await using var db = factory.CreateDbContext();
            return (await db.CommunicationSources
                    .Where(e => e.Name.Contains(query))
                    .Select(e => new { e.Id, e.Name })
                    .Take(50)
                    .ToArrayAsync())
                .Select(e => new Option<int>(e.Name, e.Id))
                .ToArray();
        };
    }

    private static AsyncSelectLookupDelegate<int> LookupCommunicationSource(Test21ContextFactory factory)
    {
        return async id =>
        {
            await using var db = factory.CreateDbContext();
            var communicationSource = await db.CommunicationSources.FirstOrDefaultAsync(e => e.Id == id);
            if (communicationSource == null) return null;
            return new Option<int>(communicationSource.Name, communicationSource.Id);
        };
    }
}