using Library.Results;
using Microsoft.AspNetCore.Http;

namespace Library.Mapper;

public class ResultMapper : IResultMapper
{
    public MappedResult Map(ServiceResult serviceResult)
    {
        if (serviceResult is null)
        {
            throw new ArgumentNullException(nameof(serviceResult));
        }
        if (serviceResult.Success)
        {
            return new MappedResult(
                statusCode: StatusCodes.Status200OK,
                body: ApiResult.Ok(serviceResult.Message)
                );
        }
        else
        {
            if (serviceResult.ErrorCode is null)
            {
                throw new InvalidOperationException(nameof(serviceResult.ErrorCode));
            }

            return new MappedResult(
                 statusCode: MapStatusCode(serviceResult.ErrorStatus),
                 body: ApiResult.Failure(serviceResult.ErrorCode, serviceResult.Message)
                );

        }
    }

    public MappedResult<T> Map<T>(ServiceResult<T> serviceResult)
    {
        if (serviceResult is null)
        {
            throw new ArgumentNullException(nameof(serviceResult));
        }
        if (serviceResult.Success)
        {
            if (serviceResult.Data is null)
            {
                throw new InvalidOperationException(nameof(serviceResult.Data));
            }
            return new MappedResult<T>(
                statusCode: StatusCodes.Status200OK,
                body: ApiResult<T>.Ok(serviceResult.Data, serviceResult.Message)
                );
        }
        else
        {
            if (serviceResult.ErrorCode is null)
            {
                throw new InvalidOperationException(nameof(serviceResult.ErrorCode));
            }
            return new MappedResult<T>(
                statusCode: MapStatusCode(serviceResult.ErrorStatus),
                body: ApiResult<T>.Failure(serviceResult.ErrorCode, serviceResult.Message));

        }
    }

    private static int MapStatusCode(ErrorStatus errorStatus)
    {
        return errorStatus switch
        {
            ErrorStatus.Validation => StatusCodes.Status400BadRequest,
            ErrorStatus.NotFound => StatusCodes.Status404NotFound,
            ErrorStatus.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
    }
}
