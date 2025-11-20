namespace Test21.Apps.Views;

public class ActivityTypeCreateDialog(IState<bool> isOpen, RefreshToken refreshToken) : ViewBase
{
    private record ActivityTypeCreateRequest
    {
        [Required]
        public string Name { get; init; } = "";
    }

    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var activityType = UseState(() => new ActivityTypeCreateRequest());

        UseEffect(() =>
        {
            var activityTypeId = CreateActivityType(factory, activityType.Value);
            refreshToken.Refresh(activityTypeId);
        }, [activityType]);

        return activityType
            .ToForm()
            .ToDialog(isOpen, title: "Create Activity Type", submitTitle: "Create");
    }

    private int CreateActivityType(Test21ContextFactory factory, ActivityTypeCreateRequest request)
    {
        using var db = factory.CreateDbContext();

        var activityType = new ActivityType
        {
            Name = request.Name,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        db.ActivityTypes.Add(activityType);
        db.SaveChanges();

        return activityType.Id;
    }
}