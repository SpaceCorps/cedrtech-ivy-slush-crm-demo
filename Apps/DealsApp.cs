using Test21.Apps.Views;

namespace Test21.Apps;

[App(icon: Icons.Briefcase, path: ["Apps"])]
public class DealsApp : ViewBase
{
    public override object? Build()
    {
        return this.UseBlades(() => new DealListBlade(), "Search");
    }
}
