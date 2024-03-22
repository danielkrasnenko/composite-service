using SharedKernel.Enums;

namespace CompositeService.Web.Common.Dtos;

public class GetAppConfigurationResponse
{
    public EnumsResponse Enums { get; set; } = null!;

    public MappingsResponse Mappings { get; set; } = null!;

    public CollectionsResponse Collections { get; set; } = null!;
}

public class EnumsResponse
{
    public List<EnumResponse<Language>> Languages { get; set; } = null!;

    public List<CurrencyEnumResponse<Currency>> Currencies { get; set; } = null!;

    public List<EnumResponse<Profession>> Professions { get; set; } = null!;

    public List<EnumResponse<Specialization>> Specializations { get; set; } = null!;

    public List<EnumResponse<ServiceTier>> ServiceTiers { get; set; } = null!;

    public List<EnumResponse<UserToProfileReportCause>> UserToProfileReportCauses { get; set; } = null!;

    public List<EnumResponse<UserToServiceReportCause>> UserToServiceReportCauses { get; set; } = null!;
}

public class EnumResponse<TEnum> where TEnum : struct, Enum
{
    public TEnum Value { get; set; }

    public string Label { get; set; } = null!;
}

public class CurrencyEnumResponse<TEnum> : EnumResponse<TEnum> where TEnum : struct, Enum
{
    public string Symbol { get; set; } = null!;
}

public class MappingsResponse
{
    public IReadOnlyDictionary<Profession, IReadOnlyList<Specialization>> ProfessionToSpecializations { get; set; } =
        null!;
}

public class CollectionsResponse
{
    public IReadOnlyCollection<Language> ProfileLanguages { get; set; } = null!;

    public IReadOnlyCollection<Currency> ServiceCurrencies { get; set; } = null!;
}