using Library.Mapper;
using Library.Results;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers
{
    public abstract class BaseController : ControllerBase
    {
        private readonly IResultMapper _resultMapper;
        protected BaseController (IResultMapper resultMapper)
        {
            _resultMapper = resultMapper;
        }
        protected IActionResult ToActionResult (ServiceResult serviceResult)
        {
            var mappedResult = _resultMapper.Map(serviceResult);
            return StatusCode(mappedResult.StatusCode, mappedResult.Body);
        }
        protected IActionResult ToActionResult<T> (ServiceResult<T> serviceResult)
        {
            var mappedResult = _resultMapper.Map(serviceResult);
            return StatusCode(mappedResult.StatusCode, mappedResult.Body);
        }
    }
}
