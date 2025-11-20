namespace Test21.Apps.Views;

public class CommunicationSourceCreateDialog(IState<bool> isOpen, RefreshToken refreshToken) : ViewBase
{
    private record CommunicationSourceCreateRequest
    {
        [Required]
        public string Name { get; init; } = "";
    }

    public override object? Build()
    {
        var factory = UseService<Test21ContextFactory>();
        var communicationSource = UseState(() => new CommunicationSourceCreateRequest());

        UseEffect(() =>
        {
            var communicationSourceId = CreateCommunicationSource(factory, communicationSource.Value);
            refreshToken.Refresh(communicationSourceId);
        }, [communicationSource]);

        return communicationSource
            .ToForm()
            .ToDialog(isOpen, title: "Create Communication Source", submitTitle: "Create");
    }

    private int CreateCommunicationSource(Test21ContextFactory factory, CommunicationSourceCreateRequest request)
    {
        using var db = factory.CreateDbContext();

        var communicationSource = new CommunicationSource
        {
            Name = request.Name,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        db.CommunicationSources.Add(communicationSource);
        db.SaveChanges();

        return communicationSource.Id;
    }
}