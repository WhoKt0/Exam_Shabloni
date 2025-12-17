namespace PaymentProcessingSystem.Application.Validation;

public sealed class ValidationResult
{
    private readonly List<string> _errors = new();

    public bool IsValid => _errors.Count == 0;
    public IReadOnlyList<string> Errors => _errors;

    public static ValidationResult Ok() => new();

    public static ValidationResult Fail(params string[] errors)
    {
        var r = new ValidationResult();
        r._errors.AddRange(errors.Where(e => !string.IsNullOrWhiteSpace(e)));
        return r;
    }

    public void AddError(string message)
    {
        if (!string.IsNullOrWhiteSpace(message))
            _errors.Add(message);
    }
}
