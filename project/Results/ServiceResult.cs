namespace Library.Results;

public class ServiceResult
{
    ///removing the setter means that you only can set a value in property while constructor is executing , and nowhere else. 
    public bool Success { get; }
    public ErrorStatus ErrorStatus { get; }
    public string? ErrorCode { get; }
    public List<string>? DuplicateList { get; }
    public string? Message { get; }

    protected ServiceResult(bool success, ErrorStatus errorStatus, string? errorCode = null, string? message = null, List<string>? duplicateList = null)
    {
        if (!Enum.IsDefined(typeof(ErrorStatus), errorStatus))
        {
            throw new ArgumentOutOfRangeException(nameof(errorStatus), "The provided error status is not valid.");
        }
        if (success)
        {
            if (errorStatus != ErrorStatus.None)
            {
                throw new ArgumentException("in success status, errorstatus must always be 'none'! ", nameof(errorStatus));
            }
            if (!string.IsNullOrWhiteSpace(errorCode))
            {
                throw new ArgumentException("in success status, errorCode must be null or empty! ", nameof(errorCode));
            }
        }
        else
        {
            if (errorStatus == ErrorStatus.None)
            {
                throw new ArgumentException("Choose a valid error status.", nameof(errorStatus));
            }
            if (string.IsNullOrWhiteSpace(errorCode))
            {
                throw new ArgumentException("Error code is required on failure.", nameof(errorCode));
            }
        }

        Success = success;
        ErrorStatus = errorStatus;
        ErrorCode = errorCode;
        Message = message;
        DuplicateList = duplicateList;
    }
    public static ServiceResult Ok(string? message = null)
    {
        return new ServiceResult(true, ErrorStatus.None, null, message, null);
    }
    public static ServiceResult Failure(ErrorStatus errorStatus, string errorCode, string? message = null,
                                        List<string>? duplicateList = null)
    {
        return new ServiceResult(false, errorStatus, errorCode, message, duplicateList);
    }
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; }
    private ServiceResult(bool success, ErrorStatus errorStatus, string? errorCode, T? data, string? message = null, List<string>? duplicateList = null)
        : base(success, errorStatus, errorCode, message, duplicateList)
    {
        Data = data;
    }
    public static ServiceResult<T> Ok(T data, string? message = null)
    {
        ArgumentNullException.ThrowIfNull(data);
        return new ServiceResult<T>(true, ErrorStatus.None, null, data, message, null);
    }
    public static new ServiceResult<T> Failure(ErrorStatus errorStatus, string errorCode, string? message = null, List<string>? duplicateList = null)
    {
        return new ServiceResult<T>(false, errorStatus, errorCode, default, message, duplicateList);
    }
}