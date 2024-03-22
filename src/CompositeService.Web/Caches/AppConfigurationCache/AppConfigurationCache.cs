using System.Globalization;
using CompositeService.Web.Common.Dtos;
using CompositeService.Web.Resources.Enums.Currencies;
using CompositeService.Web.Resources.Enums.Languages;
using CompositeService.Web.Resources.Enums.Professions;
using CompositeService.Web.Resources.Enums.ServiceTiers;
using CompositeService.Web.Resources.Enums.Specializations;
using CompositeService.Web.Resources.Enums.UserToProfileReportCauses;
using CompositeService.Web.Resources.Enums.UserToServiceReportCauses;
using CompositeService.Web.Resources.Exceptions;
using SharedKernel.Enums;
using SharedKernel.Exceptions.Base;
using SharedKernel.Extensions;
using SharedKernel.Helpers;

namespace CompositeService.Web.Caches.AppConfigurationCache;

public class AppConfigurationCache : IAppConfigurationCache
{
    private readonly Dictionary<string, GetAppConfigurationResponse> _specificCultureResponses = new();

    private readonly Dictionary<string, GetAppConfigurationResponse> _genericCultureResponses = new();

    private readonly GetAppConfigurationResponse _defaultResponse = GenerateConfig(new CultureInfo(""));

    public void Initialize()
    {
        var appLanguages = Enum.GetValues<AppLanguage>();

        var specificCultures = appLanguages.Select(l => new CultureInfo(l.GetIsoName())).ToList();

        foreach (var specificCulture in specificCultures)
        {
            _specificCultureResponses.TryAdd(specificCulture.Name, GenerateConfig(specificCulture));
        }

        foreach (var genericCulture in specificCultures.Select(sc => sc.Parent))
        {
            if (!_genericCultureResponses.ContainsKey(genericCulture.Name))
            {
                _genericCultureResponses.Add(genericCulture.Name, GenerateConfig(genericCulture));
            }
        }
    }

    public GetAppConfigurationResponse GetAppConfiguration()
    {
        if (_specificCultureResponses.TryGetValue(CultureInfo.CurrentCulture.Name, out var specificResponse))
        {
            return specificResponse;
        }

        if (_genericCultureResponses.TryGetValue(CultureInfo.CurrentCulture.TwoLetterISOLanguageName, out var genericResponse))
        {
            return genericResponse;
        }

        return _defaultResponse;
    }

    private static GetAppConfigurationResponse GenerateConfig(CultureInfo cultureInfo) => new()
    {
        Enums = new EnumsResponse
        {
            Languages = Enum.GetValues<Language>()
                .Select(l => new EnumResponse<Language>
                {
                    Value = l,
                    Label = LanguageResources.ResourceManager.GetString(l.ToString(), cultureInfo) ??
                            throw new InvalidApplicationStateException(ExceptionResources.ApplicationInvalidState)
                })
                .ToList(),
            Currencies = Enum.GetValues<Currency>()
                .Select(c => new CurrencyEnumResponse<Currency>
                {
                    Value = c,
                    Label = CurrencyResources.ResourceManager.GetString(c.ToString(), cultureInfo) ??
                            throw new InvalidApplicationStateException(ExceptionResources.ApplicationInvalidState),
                    Symbol = c.GetSymbol()
                }).ToList(),
            Professions = Enum.GetValues<Profession>()
                .Select(p => new EnumResponse<Profession>
                {
                    Value = p,
                    Label = ProfessionResources.ResourceManager.GetString(p.ToString(), cultureInfo) ??
                            throw new InvalidApplicationStateException(ExceptionResources
                                .ApplicationInvalidState)
                })
                .ToList(),
            Specializations = Enum.GetValues<Specialization>()
                .Select(s => new EnumResponse<Specialization>
                {
                    Value = s,
                    Label = SpecializationResources.ResourceManager.GetString(s.ToString(), cultureInfo) ??
                            throw new InvalidApplicationStateException(ExceptionResources.ApplicationInvalidState)
                }).ToList(),
            ServiceTiers = Enum.GetValues<ServiceTier>()
                .Select(t => new EnumResponse<ServiceTier>
                {
                    Value = t,
                    Label = ServiceTierResources.ResourceManager.GetString(t.ToString(), cultureInfo) ??
                            throw new InvalidApplicationStateException(ExceptionResources.ApplicationInvalidState)
                }).ToList(),
            UserToProfileReportCauses = Enum.GetValues<UserToProfileReportCause>()
                .Select(c => new EnumResponse<UserToProfileReportCause>
                {
                    Value = c,
                    Label = UserToProfileReportCauseResources.ResourceManager.GetString(c.ToString(), cultureInfo) ??
                            throw new InvalidApplicationStateException(ExceptionResources.ApplicationInvalidState)
                }).ToList(),
            UserToServiceReportCauses = Enum.GetValues<UserToServiceReportCause>()
                .Select(c => new EnumResponse<UserToServiceReportCause>
                {
                    Value = c,
                    Label = UserToServiceReportCauseResources.ResourceManager.GetString(c.ToString(), cultureInfo) ??
                            throw new InvalidApplicationStateException(ExceptionResources.ApplicationInvalidState)
                }).ToList()
        },
        Mappings = new MappingsResponse
        {
            ProfessionToSpecializations = ProfessionAndSpecializationHelper.ProfessionToSpecializationsMap
        },
        Collections = new CollectionsResponse
        {
            ProfileLanguages = LanguageHelper.ProfileLanguages,
            ServiceCurrencies = CurrencyHelper.ServiceCurrencies
        }
    };
}