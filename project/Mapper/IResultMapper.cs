using Library.Results;
using Microsoft.AspNetCore.Mvc;
namespace Library.Mapper;

public interface IResultMapper
{
    MappedResult Map(ServiceResult serviceResult);
    MappedResult<T> Map<T>(ServiceResult<T> serviceResult);
}
