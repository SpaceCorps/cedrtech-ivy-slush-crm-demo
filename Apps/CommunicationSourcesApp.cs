using Test21.Apps.Views;

namespace Test21.Apps;

[App(icon: Icons.Phone, path: ["Settings"])]
public class CommunicationSourcesApp : ViewBase
{
    public override object? Build()
    {
        return this.UseBlades(() => new CommunicationSourceListBlade(), "Search");
    }
}
