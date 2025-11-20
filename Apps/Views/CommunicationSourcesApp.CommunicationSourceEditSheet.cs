namespace Test21.Apps.Views;

public class CommunicationSourceEditSheet(IState<bool> isOpen, RefreshToken refreshToken, int communicationSourceId) : ViewBase
{
    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var communicationSource = UseState(() => factory.CreateDbContext().CommunicationSources.FirstOrDefault(e => e.Id == communicationSourceId)!);

        UseEffect(() =>
        {
            using var db = factory.CreateDbContext();
            communicationSource.Value.UpdatedAt = DateTime.UtcNow;
            db.CommunicationSources.Update(communicationSource.Value);
            db.SaveChanges();
            refreshToken.Refresh();
        }, [communicationSource]);

        return communicationSource
            .ToForm()
            .Remove(e => e.Id, e => e.CreatedAt, e => e.UpdatedAt)
            .ToSheet(isOpen, "Edit Communication Source");
    }
}