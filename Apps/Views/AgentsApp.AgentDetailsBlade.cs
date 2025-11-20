namespace Test21.Apps.Views;

public class AgentDetailsBlade(int agentId) : ViewBase
{
    public override object? Build()
    {
        var factory = this.UseService<Test21ContextFactory>();
        var blades = this.UseContext<IBladeController>();
        var refreshToken = this.UseRefreshToken();
        var agent = this.UseState<Agent?>();
        var activityCount = this.UseState<int>();
        var dealCount = this.UseState<int>();
        var (alertView, showAlert) = this.UseAlert();

        this.UseEffect(async () =>
        {
            var db = factory.CreateDbContext();
            agent.Set(await db.Agents.SingleOrDefaultAsync(e => e.Id == agentId));
            activityCount.Set(await db.Activities.CountAsync(e => e.AgentId == agentId));
            dealCount.Set(await db.Deals.CountAsync(e => e.AgentId == agentId));
        }, [EffectTrigger.AfterInit(), refreshToken]);

        if (agent.Value == null) return null;

        var agentValue = agent.Value;

        void OnDelete()
        {
            showAlert("Are you sure you want to delete this agent?", result =>
            {
                if (result.IsOk())
                {
                    Delete(factory);
                    blades.Pop(refresh: true);
                }
            }, "Delete Agent", AlertButtonSet.OkCancel);
        };

        var dropDown = Icons.Ellipsis
            .ToButton()
            .Ghost()
            .WithDropDown(
                MenuItem.Default("Delete").Icon(Icons.Trash).HandleSelect(OnDelete)
            );

        var editBtn = new Button("Edit")
            .Outline()
            .Icon(Icons.Pencil)
            .ToTrigger((isOpen) => new AgentEditSheet(isOpen, refreshToken, agentId));

        var detailsCard = new Card(
            content: new
                {
                    FullName = $"{agentValue.FirstName} {agentValue.LastName}",
                    agentValue.Email,
                    agentValue.Phone
                }.ToDetails()
                .RemoveEmpty()
                .Builder(e => e.Email, e => e.CopyToClipboard()),
            footer: Layout.Horizontal().Gap(2).Align(Align.Right)
                    | dropDown
                    | editBtn
        ).Title("Agent Details").Width(Size.Units(100));

        var relatedCard = new Card(
            new List(
                new ListItem("Activities", onClick: _ =>
                {
                    blades.Push(this, new AgentActivitiesBlade(agentId), "Activities");
                }, badge: activityCount.Value.ToString("N0")),
                new ListItem("Deals", onClick: _ =>
                {
                    blades.Push(this, new AgentDealsBlade(agentId), "Deals");
                }, badge: dealCount.Value.ToString("N0"))
            ));

        return new Fragment()
               | (Layout.Vertical() | detailsCard | relatedCard)
               | alertView;
    }

    private void Delete(Test21ContextFactory dbFactory)
    {
        using var db = dbFactory.CreateDbContext();
        var agent = db.Agents.FirstOrDefault(e => e.Id == agentId)!;
        db.Agents.Remove(agent);
        db.SaveChanges();
    }
}