namespace BinaInsaat.MVC.Services;

public sealed class ApiResult<T>
{
    private ApiResult(bool success, T? value, int statusCode, string? errorMessage)
    {
        Success = success;
        Value = value;
        StatusCode = statusCode;
        ErrorMessage = errorMessage;
    }

    public bool Success { get; }
    public T? Value { get; }
    public int StatusCode { get; }
    public string? ErrorMessage { get; }

    public static ApiResult<T> Ok(T value, int statusCode = 200) => new(true, value, statusCode, null);
    public static ApiResult<T> Fail(string errorMessage, int statusCode) => new(false, default, statusCode, errorMessage);
}
