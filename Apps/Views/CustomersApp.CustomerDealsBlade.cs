namespace Test21.Apps.Views;

public class CustomerDealsBlade(int customerId) : ViewBase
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
            deals.Set(await db.Deals.Include(e => e.DealStatus).Include(e => e.Agent).Where(e => e.CustomerId == customerId).ToArrayAsync());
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
        };

        if (deals.Value == null) return null;

        var table = deals.Value.Select(e => new
            {
                Title = e.Title,
                Amount = e.Amount,
                Status = e.DealStatus.Name,
                Agent = e.Agent != null ? $"{e.Agent.FirstName} {e.Agent.LastName}" : "Unassigned",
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
                        .ToTrigger((isOpen) => new CustomerDealsEditSheet(isOpen, refreshToken, e.Id))
            })
            .ToTable()
            .RemoveEmptyColumns();

        var addBtn = new Button("Add Deal").Icon(Icons.Plus).Outline()
            .ToTrigger((isOpen) => new CustomerDealsCreateDialog(isOpen, refreshToken, customerId));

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