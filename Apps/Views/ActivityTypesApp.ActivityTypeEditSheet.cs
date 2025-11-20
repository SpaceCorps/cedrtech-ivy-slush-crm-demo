namespace Test21.Apps.Views;

public class ActivityTypeEditSheet(IState<bool> isOpen, RefreshToken refreshToken, int activityTypeId) : ViewBase
{
    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var activityType = UseState(() => factory.CreateDbContext().ActivityTypes.FirstOrDefault(e => e.Id == activityTypeId)!);

        UseEffect(() =>
        {
            using var db = factory.CreateDbContext();
            activityType.Value.UpdatedAt = DateTime.UtcNow;
            db.ActivityTypes.Update(activityType.Value);
            db.SaveChanges();
            refreshToken.Refresh();
        }, [activityType]);

        return activityType
            .ToForm()
            .Builder(e => e.Name, e => e.ToTextInput())
            .Remove(e => e.Id, e => e.CreatedAt, e => e.UpdatedAt)
            .ToSheet(isOpen, "Edit Activity Type");
    }
}