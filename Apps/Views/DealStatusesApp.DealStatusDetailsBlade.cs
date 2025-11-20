namespace Test21.Apps.Views;

public class DealStatusDetailsBlade(int dealStatusId) : ViewBase
{
    public override object? Build()
    {
        var factory = this.UseService<Test21ContextFactory>();
        var blades = this.UseContext<IBladeController>();
        var refreshToken = this.UseRefreshToken();
        var dealStatus = this.UseState<DealStatus?>();
        var dealCount = this.UseState<int>();
        var (alertView, showAlert) = this.UseAlert();

        this.UseEffect(async () =>
        {
            var db = factory.CreateDbContext();
            dealStatus.Set(await db.DealStatuses.SingleOrDefaultAsync(e => e.Id == dealStatusId));
            dealCount.Set(await db.Deals.CountAsync(e => e.DealStatusId == dealStatusId));
        }, [EffectTrigger.AfterInit(), refreshToken]);

        if (dealStatus.Value == null) return null;

        var dealStatusValue = dealStatus.Value;

        void OnDelete()
        {
            showAlert("Are you sure you want to delete this deal status?", result =>
            {
                if (result.IsOk())
                {
                    Delete(factory);
                    blades.Pop(refresh: true);
                }
            }, "Delete Deal Status", AlertButtonSet.OkCancel);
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
            .ToTrigger((isOpen) => new DealStatusEditSheet(isOpen, refreshToken, dealStatusId));

        var detailsCard = new Card(
            content: new
                {
                    dealStatusValue.Id,
                    dealStatusValue.Name
                }.ToDetails()
                .RemoveEmpty()
                .Builder(e => e.Id, e => e.CopyToClipboard()),
            footer: Layout.Horizontal().Gap(2).Align(Align.Right)
                    | dropDown
                    | editBtn
        ).Title("Deal Status Details").Width(Size.Units(100));

        var relatedCard = new Card(
            new List(
                new ListItem("Deals", onClick: _ =>
                {
                    blades.Push(this, new DealStatusDealsBlade(dealStatusId), "Deals");
                }, badge: dealCount.Value.ToString("N0"))
            ));

        return new Fragment()
               | (Layout.Vertical() | detailsCard | relatedCard)
               | alertView;
    }

    private void Delete(Test21ContextFactory dbFactory)
    {
        using var db = dbFactory.CreateDbContext();
        var dealStatus = db.DealStatuses.FirstOrDefault(e => e.Id == dealStatusId)!;
        db.DealStatuses.Remove(dealStatus);
        db.SaveChanges();
    }
}