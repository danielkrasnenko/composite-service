using CompositeService.Web.Interfaces;

namespace CompositeService.Web.Extensions;

public static class CachesWarmupWebApplicationExtensions
{
    public static void WarmUpCaches(this WebApplication app)
    {
        var initializableCaches = app.Services.GetRequiredService<IEnumerable<IInitializable>>();

        foreach (var initializableCache in initializableCaches)
        {
            initializableCache.Initialize();
        }
    }
}