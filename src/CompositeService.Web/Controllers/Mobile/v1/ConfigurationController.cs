using CompositeService.Web.Common.Dtos;
using CompositeService.Web.Resources.Enums.Professions;
using CompositeService.Web.Resources.Enums.ProfileLanguages;
using CompositeService.Web.Resources.Enums.ServiceCurrencies;
using CompositeService.Web.Resources.Enums.ServiceTiers;
using CompositeService.Web.Resources.Enums.Specializations;
using CompositeService.Web.Resources.Enums.UserToProfileReportCauses;
using CompositeService.Web.Resources.Enums.UserToServiceReportCauses;
using CompositeService.Web.Resources.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Enums;
using SharedKernel.Exceptions.Base;
using SharedKernel.Extensions;
using SharedKernel.Helpers;

namespace CompositeService.Web.Controllers.Mobile.v1;

/// <summary>
/// Configuration Controller
/// </summary>
[Route("api/mobile/v{version:apiVersion}/configuration")]
[AllowAnonymous]
[ApiVersion("1.0")]
public class ConfigurationController : ApiController
{
    /// <summary>
    /// Get app configuration
    /// </summary>
    /// <returns>App configuration</returns>
    [HttpGet]
    public GetAppConfigurationResponse GetConfiguration()
    {
        return new GetAppConfigurationResponse
        {
            Enums = new EnumsResponse
            {
                ProfileLanguages = Enum.GetValues<ProfileLanguage>()
                    .Select(l => new EnumResponse<ProfileLanguage>
                    {
                        Value = l,
                        Label = ProfileLanguageResources.ResourceManager.GetString(l.ToString()) ??
                                throw new InvalidApplicationStateException(ExceptionResources.ApplicationInvalidState)
                    })
                    .ToList(),
                Professions = Enum.GetValues<Profession>()
                    .Select(p => new EnumResponse<Profession>
                    {
                        Value = p,
                        Label = ProfessionResources.ResourceManager.GetString(p.ToString()) ??
                                throw new InvalidApplicationStateException(ExceptionResources
                                    .ApplicationInvalidState)
                    })
                    .ToList(),
                Specializations = Enum.GetValues<Specialization>()
                    .Select(s => new EnumResponse<Specialization>
                    {
                        Value = s,
                        Label = SpecializationResources.ResourceManager.GetString(s.ToString()) ??
                                throw new InvalidApplicationStateException(ExceptionResources.ApplicationInvalidState)
                    }).ToList(),
                ServiceCurrencies = Enum.GetValues<ServiceCurrency>()
                    .Select(c => new CurrencyEnumResponse<ServiceCurrency>
                    {
                        Value = c,
                        Label = ServiceCurrencyResources.ResourceManager.GetString(c.ToString()) ??
                                throw new InvalidApplicationStateException(ExceptionResources.ApplicationInvalidState),
                        Symbol = c.GetSymbol()
                    }).ToList(),
                ServiceTiers = Enum.GetValues<ServiceTier>()
                    .Select(t => new EnumResponse<ServiceTier>
                    {
                        Value = t,
                        Label = ServiceTierResources.ResourceManager.GetString(t.ToString()) ??
                                throw new InvalidApplicationStateException(ExceptionResources.ApplicationInvalidState)
                    }).ToList(),
                UserToProfileReportCauses = Enum.GetValues<UserToProfileReportCause>()
                    .Select(c => new EnumResponse<UserToProfileReportCause>
                    {
                        Value = c,
                        Label = UserToProfileReportCauseResources.ResourceManager.GetString(c.ToString()) ??
                                throw new InvalidApplicationStateException(ExceptionResources.ApplicationInvalidState)
                    }).ToList(),
                UserToServiceReportCauses = Enum.GetValues<UserToServiceReportCause>()
                    .Select(c => new EnumResponse<UserToServiceReportCause>
                    {
                        Value = c,
                        Label = UserToServiceReportCauseResources.ResourceManager.GetString(c.ToString()) ??
                                throw new InvalidApplicationStateException(ExceptionResources.ApplicationInvalidState)
                    }).ToList()
            },
            Mappings = new MappingsResponse
            {
                ProfessionToSpecializations = ProfessionAndSpecializationHelper.ProfessionToSpecializationsMap
            }
        };
    }
}