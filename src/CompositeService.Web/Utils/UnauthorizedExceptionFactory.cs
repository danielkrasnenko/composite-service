using CompositeService.Web.Resources.Exceptions;
using SharedKernel.Exceptions.Web;
using SharedKernel.Utils.UnauthorizedExceptionFactory;

namespace CompositeService.Web.Utils;

public class UnauthorizedExceptionFactory : IUnauthorizedExceptionFactory
{
    public UnauthorizedException Create() => new(ExceptionResources.UnauthorizedExceptionMessage);
}