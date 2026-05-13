using System.Text.Json.Serialization;

namespace EventBus.Events;

public class IntegrationEvent
{
    [JsonInclude]
    public Guid Id { get; private init; } = Guid.NewGuid();

    [JsonInclude]
    public DateTime CreatedAt { get; private init; } = DateTime.UtcNow;
}
