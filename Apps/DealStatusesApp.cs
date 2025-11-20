using Test21.Apps.Views;

namespace Test21.Apps;

[App(icon: Icons.Tag, path: ["Settings"])]
public class DealStatusesApp : ViewBase
{
    public override object? Build()
    {
        return this.UseBlades(() => new DealStatusListBlade(), "Search");
    }
}
