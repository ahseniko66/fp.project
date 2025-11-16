namespace EcoTrack.Core.Models;

public readonly record struct EcoAction(
    Guid Id,
    string Category,
    string Description,
    int Points,
    DateTimeOffset Time
);
