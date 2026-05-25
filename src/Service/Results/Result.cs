namespace Service.Results;

public sealed class Result<T>
{
    private Result(T? value, IReadOnlyCollection<string> errors)
    {
        Value = value;
        Errors = errors;
    }

    public T? Value { get; }
    public IReadOnlyCollection<string> Errors { get; }
    public bool IsSuccess => Errors.Count == 0;

    public static Result<T> Success(T value) => new(value, Array.Empty<string>());
    public static Result<T> Failure(params string[] errors) => new(default, errors);
}
