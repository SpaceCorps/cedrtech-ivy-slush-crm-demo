namespace Test21.Apps.Views;

public class DealDetailsBlade(int dealId) : ViewBase
{
    public override object? Build()
    {
        var factory = this.UseService<Test21ContextFactory>();
        var blades = this.UseContext<IBladeController>();
        var refreshToken = this.UseRefreshToken();
        var deal = this.UseState<Deal?>();
        var activityCount = this.UseState<int>();
        var (alertView, showAlert) = this.UseAlert();

        this.UseEffect(async () =>
        {
            var db = factory.CreateDbContext();
            deal.Set(await db.Deals
                .Include(e => e.Customer)
                .Include(e => e.Agent)
                .Include(e => e.DealStatus)
                .SingleOrDefaultAsync(e => e.Id == dealId));
            activityCount.Set(await db.Activities.CountAsync(e => e.DealId == dealId));
        }, [EffectTrigger.AfterInit(), refreshToken]);

        if (deal.Value == null) return null;

        var dealValue = deal.Value;

        void OnDelete()
        {
            showAlert("Are you sure you want to delete this deal?", result =>
            {
                if (result.IsOk())
                {
                    Delete(factory);
                    blades.Pop(refresh: true);
                }
            }, "Delete Deal", AlertButtonSet.OkCancel);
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
            .ToTrigger((isOpen) => new DealEditSheet(isOpen, refreshToken, dealId));

        var detailsCard = new Card(
            content: new
                {
                    dealValue.Id,
                    dealValue.Title,
                    CustomerName = dealValue.Customer.Name,
                    AgentName = dealValue.Agent != null ? $"{dealValue.Agent.FirstName} {dealValue.Agent.LastName}" : "N/A",
                    DealStatus = dealValue.DealStatus.Name,
                    dealValue.Amount,
                    CloseDate = dealValue.CloseDate?.ToString("d") ?? "N/A"
                }.ToDetails()
                .RemoveEmpty()
                .Builder(e => e.Id, e => e.CopyToClipboard()),
            footer: Layout.Horizontal().Gap(2).Align(Align.Right)
                    | dropDown
                    | editBtn
        ).Title("Deal Details").Width(Size.Units(100));

        var relatedCard = new Card(
            new List(
                new ListItem("Activities", onClick: _ =>
                {
                    blades.Push(this, new DealActivitiesBlade(dealId), "Activities");
                }, badge: activityCount.Value.ToString("N0"))
            ));

        return new Fragment()
               | (Layout.Vertical() | detailsCard | relatedCard)
               | alertView;
    }

    private void Delete(Test21ContextFactory dbFactory)
    {
        using var db = dbFactory.CreateDbContext();
        var deal = db.Deals.FirstOrDefault(e => e.Id == dealId)!;
        db.Deals.Remove(deal);
        db.SaveChanges();
    }
}