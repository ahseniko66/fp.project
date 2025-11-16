namespace EcoTrack.Core.Models;

public readonly record struct DailyLog(
    DateOnly Date,
    IReadOnlyList<EcoAction> Actions
)
{
    public DailyLog AddAction(EcoAction action)
    {
        var newList = Actions?.ToList() ?? new List<EcoAction>();
        newList.Add(action);
        return new DailyLog(Date, newList.AsReadOnly());
    }
}
