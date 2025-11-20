using Test21.Apps.Views;

namespace Test21.Apps;

[App(icon: Icons.Activity, path: ["Settings"])]
public class ActivityTypesApp : ViewBase
{
    public override object? Build()
    {
        return this.UseBlades(() => new ActivityTypeListBlade(), "Search");
    }
}
