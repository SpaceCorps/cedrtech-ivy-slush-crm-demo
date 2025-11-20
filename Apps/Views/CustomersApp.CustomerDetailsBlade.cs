namespace Test21.Apps.Views;

public class CustomerDetailsBlade(int customerId) : ViewBase
{
    public override object? Build()
    {
        var factory = this.UseService<Test21ContextFactory>();
        var blades = this.UseContext<IBladeController>();
        var refreshToken = this.UseRefreshToken();
        var customer = this.UseState<Customer?>();
        var dealCount = this.UseState<int>();
        var (alertView, showAlert) = this.UseAlert();

        this.UseEffect(async () =>
        {
            var db = factory.CreateDbContext();
            customer.Set(await db.Customers.Include(e => e.Deals).SingleOrDefaultAsync(e => e.Id == customerId));
            dealCount.Set(await db.Deals.CountAsync(e => e.CustomerId == customerId));
        }, [EffectTrigger.AfterInit(), refreshToken]);

        if (customer.Value == null) return null;

        var customerValue = customer.Value;

        void OnDelete()
        {
            showAlert("Are you sure you want to delete this customer?", result =>
            {
                if (result.IsOk())
                {
                    Delete(factory);
                    blades.Pop(refresh: true);
                }
            }, "Delete Customer", AlertButtonSet.OkCancel);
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
            .ToTrigger((isOpen) => new CustomerEditSheet(isOpen, refreshToken, customerId));

        var detailsCard = new Card(
            content: new
                {
                    customerValue.Id,
                    customerValue.Name,
                    customerValue.Email,
                    customerValue.Phone,
                    customerValue.Address
                }.ToDetails()
                .RemoveEmpty()
                .Builder(e => e.Id, e => e.CopyToClipboard()),
            footer: Layout.Horizontal().Gap(2).Align(Align.Right)
                    | dropDown
                    | editBtn
        ).Title("Customer Details").Width(Size.Units(100));

        var relatedCard = new Card(
            new List(
                new ListItem("Deals", onClick: _ =>
                {
                    blades.Push(this, new CustomerDealsBlade(customerId), "Deals");
                }, badge: dealCount.Value.ToString("N0"))
            ));

        return new Fragment()
               | (Layout.Vertical() | detailsCard | relatedCard)
               | alertView;
    }

    private void Delete(Test21ContextFactory dbFactory)
    {
        using var db = dbFactory.CreateDbContext();
        var customer = db.Customers.FirstOrDefault(e => e.Id == customerId)!;
        db.Customers.Remove(customer);
        db.SaveChanges();
    }
}