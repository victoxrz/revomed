namespace AppCore.Interfaces;

public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount);
