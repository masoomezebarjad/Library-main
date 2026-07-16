namespace Library.Service.Results;

public class ServiceResult
{
    ///deleting set means that you only can set a value in property while constructor is running , and just that 
    public bool Success { get; }
    public string? Message { get; }
    public ErrorStatus ErrorStatus { get; }
    protected ServiceResult(bool success, ErrorStatus errorStatus, string? message = null)
    {
        Success = success;
        ErrorStatus = errorStatus;
        Message = message;
    }
    public static ServiceResult Ok(string? message = null)
    {
        return new ServiceResult(true, ErrorStatus.None, message);
    }
    public static ServiceResult Failure(ErrorStatus errorStatus, string message)
    {
        return new ServiceResult(false, errorStatus, message);
    }
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; }
    private ServiceResult(bool success, ErrorStatus errorStatus, T? data, string? message)
        : base(success, errorStatus, message)
    {
        Data = data;
    }
    public static ServiceResult<T> Ok(T data, string? message = null)
    {
        return new ServiceResult<T>(true, ErrorStatus.None, data, message);
    }
    public static new ServiceResult<T> Failure(ErrorStatus errorStatus, string? message)
    {
        return new ServiceResult<T>(false, errorStatus, default, message);
    }
}