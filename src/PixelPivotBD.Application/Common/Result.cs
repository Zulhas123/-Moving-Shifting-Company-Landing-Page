namespace PixelPivotBD.Application.Common;

/// <summary>
/// Explicit success/failure envelope so services never signal expected outcomes with exceptions.
/// </summary>
public class Result
{
    protected Result(bool succeeded, string? message, IEnumerable<string>? errors = null)
    {
        Succeeded = succeeded;
        Message = message;
        Errors = errors?.ToList() ?? new List<string>();
    }

    public bool Succeeded { get; }
    public string? Message { get; }
    public IReadOnlyList<string> Errors { get; }

    public static Result Success(string? message = null) => new(true, message);

    public static Result Failure(string message, IEnumerable<string>? errors = null) =>
        new(false, message, errors);
}

/// <inheritdoc cref="Result" />
public class Result<T> : Result
{
    private Result(bool succeeded, T? data, string? message, IEnumerable<string>? errors = null)
        : base(succeeded, message, errors) => Data = data;

    public T? Data { get; }

    public static Result<T> Success(T data, string? message = null) => new(true, data, message);

    public static new Result<T> Failure(string message, IEnumerable<string>? errors = null) =>
        new(false, default, message, errors);
}

/// <summary>A page of results plus the metadata the admin grids need to render a pager.</summary>
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public int TotalCount { get; init; }

    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => PageNumber < TotalPages;
    public int FirstItemIndex => TotalCount == 0 ? 0 : ((PageNumber - 1) * PageSize) + 1;
    public int LastItemIndex => Math.Min(PageNumber * PageSize, TotalCount);
}
