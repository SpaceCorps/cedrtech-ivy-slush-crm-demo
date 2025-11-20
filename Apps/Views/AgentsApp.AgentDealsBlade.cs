namespace Test21.Apps.Views;

public class AgentDealsBlade(int? agentId) : ViewBase
{
    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var refreshToken = this.UseRefreshToken();
        var deals = this.UseState<Deal[]?>();
        var (alertView, showAlert) = this.UseAlert();

        this.UseEffect(async () =>
        {
            await using var db = factory.CreateDbContext();
            if (agentId.HasValue)
            {
                deals.Set(await db.Deals.Include(e => e.Customer).Include(e => e.DealStatus)
                    .Where(e => e.AgentId == agentId).ToArrayAsync());
            }
        }, [ EffectTrigger.AfterInit(), refreshToken ]);

        Action OnDelete(int id)
        {
            return () =>
            {
                showAlert("Are you sure you want to delete this deal?", result =>
                {
                    if (result.IsOk())
                    {
                        Delete(factory, id);
                        refreshToken.Refresh();
                    }
                }, "Delete Deal", AlertButtonSet.OkCancel);
            };
        }

        if (deals.Value == null) return null;

        var table = deals.Value.Select(e => new
            {
                Title = e.Title,
                Customer = e.Customer.Name,
                Status = e.DealStatus.Name,
                Amount = e.Amount,
                CloseDate = e.CloseDate,
                _ = Layout.Horizontal().Gap(2)
                    | Icons.Ellipsis
                        .ToButton()
                        .Ghost()
                        .WithDropDown(MenuItem.Default("Delete").Icon(Icons.Trash).HandleSelect(OnDelete(e.Id)))
                    | Icons.ChevronRight
                        .ToButton()
                        .Outline()
                        .Tooltip("Edit")
                        .ToTrigger((isOpen) => new AgentDealsEditSheet(isOpen, refreshToken, e.Id))
            })
            .ToTable()
            .RemoveEmptyColumns();

        var addBtn = new Button("Add Deal").Icon(Icons.Plus).Outline()
            .ToTrigger((isOpen) => new AgentDealsCreateDialog(isOpen, refreshToken, agentId));

        return new Fragment()
               | BladeHelper.WithHeader(addBtn, table)
               | alertView;
    }

    public void Delete(Test21ContextFactory factory, int dealId)
    {
        using var db2 = factory.CreateDbContext();
        db2.Deals.Remove(db2.Deals.Single(e => e.Id == dealId));
        db2.SaveChanges();
    }
}