using Library.Results;
using Microsoft.Identity.Client;

namespace Library.Mapper;

public class MappedResult
{
    public int StatusCode { get; set; }
    public ApiResult Body { get; set; } 
    public MappedResult (int statusCode, ApiResult body)
    {
        if (statusCode < 100 || statusCode>599)
        {
            throw new ArgumentOutOfRangeException(nameof(StatusCode));
        }
        StatusCode = statusCode;
        Body = body ?? throw new ArgumentNullException (nameof(body));
    }
}
public class MappedResult<T>
{
    public int StatusCode { get; set; }
    public ApiResult<T> Body { get; set; } 
    public MappedResult(int statusCode, ApiResult<T> body)
    {
        if (statusCode < 100 || statusCode > 599)
        {
            throw new ArgumentOutOfRangeException(nameof(StatusCode));
        }
        StatusCode = statusCode;
        Body = body ?? throw new ArgumentNullException(nameof(body));
    }
}