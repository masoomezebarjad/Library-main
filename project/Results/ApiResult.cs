namespace Library.Results;

public class ApiResult
{
    public bool Success { get; }
    public string? Message { get; }
    public string? Code { get; }
    protected ApiResult(bool success, string? code = null, string? message = null)
    {
        if (success)
        {
            if (!string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("in success state, code must be null or empty", nameof(code));
            }
        }
        else
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("code is required on failure", nameof(code));
            }
        }
        Success = success;
        Code = code;
        Message = message;
    }

    public static ApiResult Ok(string? message = null)
    {
        return new ApiResult(true, null, message);
    }

    public static ApiResult Failure(string code, string? message)
    {
        return new ApiResult(false, code, message);
    }
}
public class ApiResult<T> : ApiResult
{
    public T? Data { get; }
    private ApiResult(bool success, T? data, string? code, string? message = null)
        : base(success, code, message)
    {
        Data = data;
    }
    public static ApiResult<T> Ok(T data, string? message = null)
    {
        ArgumentNullException.ThrowIfNull(data);
        return new ApiResult<T>(true, data, null, message);
    }

    public static new ApiResult<T> Failure(string code, string? message)
    {
        return new ApiResult<T>(false, default, code, message);
    }
}
