namespace DevOpsDemo.Api.Services;

public static class ProductRules
{
    public static bool IsValid(
        string? name,
        decimal price)
    {
        return !string.IsNullOrWhiteSpace(name)
            && price >= 0;
    }
}