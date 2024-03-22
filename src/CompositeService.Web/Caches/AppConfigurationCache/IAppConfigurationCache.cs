using CompositeService.Web.Common.Dtos;
using CompositeService.Web.Interfaces;

namespace CompositeService.Web.Caches.AppConfigurationCache;

public interface IAppConfigurationCache : IInitializable
{
    GetAppConfigurationResponse GetAppConfiguration();
}