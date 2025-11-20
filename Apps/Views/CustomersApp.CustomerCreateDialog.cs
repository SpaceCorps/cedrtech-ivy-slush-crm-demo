namespace Test21.Apps.Views;

public class CustomerCreateDialog(IState<bool> isOpen, RefreshToken refreshToken) : ViewBase
{
    private record CustomerCreateRequest
    {
        [Required]
        public string Name { get; init; } = "";

        [Required]
        public string Email { get; init; } = "";

        public string? Phone { get; init; }

        public string? Address { get; init; }
    }

    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var customer = UseState(() => new CustomerCreateRequest());

        UseEffect(() =>
        {
            var customerId = CreateCustomer(factory, customer.Value);
            refreshToken.Refresh(customerId);
        }, [customer]);

        return customer
            .ToForm()
            .ToDialog(isOpen, title: "Create Customer", submitTitle: "Create");
    }

    private int CreateCustomer(Test21ContextFactory factory, CustomerCreateRequest request)
    {
        using var db = factory.CreateDbContext();

        var customer = new Customer
        {
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        db.Customers.Add(customer);
        db.SaveChanges();

        return customer.Id;
    }
}