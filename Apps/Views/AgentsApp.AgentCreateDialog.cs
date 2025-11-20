namespace Test21.Apps.Views;

public class AgentCreateDialog(IState<bool> isOpen, RefreshToken refreshToken) : ViewBase
{
    private record AgentCreateRequest
    {
        [Required]
        public string FirstName { get; init; } = "";

        [Required]
        public string LastName { get; init; } = "";

        [Required]
        public string Email { get; init; } = "";

        public string? Phone { get; init; }
    }

    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var agent = UseState(() => new AgentCreateRequest());

        UseEffect(() =>
        {
            var agentId = CreateAgent(factory, agent.Value);
            refreshToken.Refresh(agentId);
        }, [agent]);

        return agent
            .ToForm()
            .Builder(e => e.FirstName, e => e.ToTextInput())
            .Builder(e => e.LastName, e => e.ToTextInput())
            .Builder(e => e.Email, e => e.ToEmailInput())
            .Builder(e => e.Phone, e => e.ToTelInput())
            .ToDialog(isOpen, title: "Create Agent", submitTitle: "Create");
    }

    private int CreateAgent(Test21ContextFactory factory, AgentCreateRequest request)
    {
        using var db = factory.CreateDbContext();

        var agent = new Agent
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        db.Agents.Add(agent);
        db.SaveChanges();

        return agent.Id;
    }
}