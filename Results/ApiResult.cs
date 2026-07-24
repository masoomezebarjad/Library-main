namespace Library.Results;

public class ApiResult
{
    public bool Success { get; }
    public string? Message { get; }
    public string? Code { get; }
    protected ApiResult(bool success, string? message = null, string? code = null)
    {
        Success = success;
        Message = message;
        Code = code;
    }
    public static ApiResult Ok(string? message = null)
    {
        return new ApiResult(true, message);
    }
    public static ApiResult Failure(string message, string code)
    {
        return new ApiResult(false, message, code);
    }
}
public class ApiResult<T> : ApiResult
{
    public T? Data { get; }
    private ApiResult(bool success, T? data, string? message = null)
        : base(success, message)
    {
        Data = data;
    }
    public static ApiResult<T> Ok(T data, string? message = null)
    {
        return new ApiResult<T>(true, data, message);
    }
}
