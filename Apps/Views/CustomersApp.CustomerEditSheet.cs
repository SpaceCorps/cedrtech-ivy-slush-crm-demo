namespace Test21.Apps.Views;

public class CustomerEditSheet(IState<bool> isOpen, RefreshToken refreshToken, int customerId) : ViewBase
{
    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var customer = UseState(() => factory.CreateDbContext().Customers.FirstOrDefault(e => e.Id == customerId)!);

        UseEffect(() =>
        {
            using var db = factory.CreateDbContext();
            customer.Value.UpdatedAt = DateTime.UtcNow;
            db.Customers.Update(customer.Value);
            db.SaveChanges();
            refreshToken.Refresh();
        }, [customer]);

        return customer
            .ToForm()
            .Builder(e => e.Name, e => e.ToTextInput())
            .Builder(e => e.Email, e => e.ToEmailInput())
            .Builder(e => e.Phone, e => e.ToTelInput())
            .Builder(e => e.Address, e => e.ToTextAreaInput())
            .Remove(e => e.Id, e => e.CreatedAt, e => e.UpdatedAt)
            .ToSheet(isOpen, "Edit Customer");
    }
}