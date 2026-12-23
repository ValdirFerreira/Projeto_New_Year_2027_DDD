namespace Catalog.Application.Common;

public sealed class ValidationAppException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public ValidationAppException(IEnumerable<string> errors)
        : base(string.Join(" ", errors))
    {
        Errors = errors.ToList();
    }
}
