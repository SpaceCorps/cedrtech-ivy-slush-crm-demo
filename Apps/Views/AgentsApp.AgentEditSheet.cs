namespace Test21.Apps.Views;

public class AgentEditSheet(IState<bool> isOpen, RefreshToken refreshToken, int agentId) : ViewBase
{
    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var agent = UseState(() => factory.CreateDbContext().Agents.FirstOrDefault(e => e.Id == agentId)!);

        UseEffect(() =>
        {
            using var db = factory.CreateDbContext();
            agent.Value.UpdatedAt = DateTime.UtcNow;
            db.Agents.Update(agent.Value);
            db.SaveChanges();
            refreshToken.Refresh();
        }, [agent]);

        return agent
            .ToForm()
            .Builder(e => e.FirstName, e => e.ToTextInput())
            .Builder(e => e.LastName, e => e.ToTextInput())
            .Builder(e => e.Email, e => e.ToEmailInput())
            .Builder(e => e.Phone, e => e.ToTelInput())
            .Remove(e => e.Id, e => e.CreatedAt, e => e.UpdatedAt)
            .ToSheet(isOpen, "Edit Agent");
    }
}