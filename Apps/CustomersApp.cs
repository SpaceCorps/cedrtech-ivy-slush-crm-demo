using Test21.Apps.Views;

namespace Test21.Apps;

[App(icon: Icons.Users, path: ["Apps"])]
public class CustomersApp : ViewBase
{
    public override object? Build()
    {
        return this.UseBlades(() => new CustomerListBlade(), "Search");
    }
}
