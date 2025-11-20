using Test21.Apps.Views;

namespace Test21.Apps;

[App(icon: Icons.Calendar, path: ["Apps"])]
public class ActivitiesApp : ViewBase
{
    public override object? Build()
    {
        return this.UseBlades(() => new ActivityListBlade(), "Search");
    }
}
