namespace Test21.Apps.Views;

public class DealStatusEditSheet(IState<bool> isOpen, RefreshToken refreshToken, int dealStatusId) : ViewBase
{
    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var dealStatus = UseState(() => factory.CreateDbContext().DealStatuses.FirstOrDefault(e => e.Id == dealStatusId)!);

        UseEffect(() =>
        {
            using var db = factory.CreateDbContext();
            dealStatus.Value.UpdatedAt = DateTime.UtcNow;
            db.DealStatuses.Update(dealStatus.Value);
            db.SaveChanges();
            refreshToken.Refresh();
        }, [dealStatus]);

        return dealStatus
            .ToForm()
            .Builder(e => e.Name, e => e.ToTextInput())
            .Remove(e => e.Id, e => e.CreatedAt, e => e.UpdatedAt)
            .ToSheet(isOpen, "Edit Deal Status");
    }
}