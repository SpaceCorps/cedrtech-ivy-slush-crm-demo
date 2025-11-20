namespace Test21.Apps.Views;

public class DealStatusCreateDialog(IState<bool> isOpen, RefreshToken refreshToken) : ViewBase
{
    private record DealStatusCreateRequest
    {
        [Required]
        public string Name { get; init; } = "";
    }

    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var dealStatus = UseState(() => new DealStatusCreateRequest());

        UseEffect(() =>
        {
            var dealStatusId = CreateDealStatus(factory, dealStatus.Value);
            refreshToken.Refresh(dealStatusId);
        }, [dealStatus]);

        return dealStatus
            .ToForm()
            .ToDialog(isOpen, title: "Create Deal Status", submitTitle: "Create");
    }

    private int CreateDealStatus(Test21ContextFactory factory, DealStatusCreateRequest request)
    {
        using var db = factory.CreateDbContext();

        var dealStatus = new DealStatus
        {
            Name = request.Name,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        db.DealStatuses.Add(dealStatus);
        db.SaveChanges();

        return dealStatus.Id;
    }
}