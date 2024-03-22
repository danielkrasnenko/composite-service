using Asp.Versioning;
using CompositeService.Web.Caches.AppConfigurationCache;
using CompositeService.Web.Common.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompositeService.Web.Controllers.Mobile.v1;

/// <summary>
/// Configuration Controller
/// </summary>
[Route("api/mobile/v{version:apiVersion}/configuration")]
[AllowAnonymous]
[ApiVersion("1.0")]
public class ConfigurationController : ApiController
{
    private readonly IAppConfigurationCache _appConfigurationCache;

    public ConfigurationController(IAppConfigurationCache appConfigurationCache)
    {
        _appConfigurationCache = appConfigurationCache;
    }

    /// <summary>
    /// Get app configuration
    /// </summary>
    /// <returns>App configuration</returns>
    [HttpGet]
    public GetAppConfigurationResponse GetConfiguration() => _appConfigurationCache.GetAppConfiguration();
}