using CompositeService.Web.Resources.Exceptions;
using SharedKernel.Exceptions.Base;
using SharedKernel.Middlewares;

namespace CompositeService.Web.Middlewares;

/// <summary>
/// A middleware for appropriate handling of thrown custom exceptions
/// in the app in the Production environment
/// </summary>
public class ProductionCustomExceptionHandlerMiddleware : CustomExceptionHandlerMiddleware
{
    public ProductionCustomExceptionHandlerMiddleware(RequestDelegate next,
        ILogger<ProductionCustomExceptionHandlerMiddleware> logger) : base(next, logger)
    {
        BaseExceptionMapper = ex => new BaseException(ExceptionResources.ApplicationInvalidState, ex.Code);
    }
}