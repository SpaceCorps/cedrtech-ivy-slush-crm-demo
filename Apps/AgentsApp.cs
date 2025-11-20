using Test21.Apps.Views;

namespace Test21.Apps;

[App(icon: Icons.UserCheck, path: ["Apps"])]
public class AgentsApp : ViewBase
{
    public override object? Build()
    {
        return this.UseBlades(() => new AgentListBlade(), "Search");
    }
}
