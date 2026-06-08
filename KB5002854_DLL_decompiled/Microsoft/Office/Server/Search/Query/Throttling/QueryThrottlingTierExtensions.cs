using System.Globalization;

namespace Microsoft.Office.Server.Search.Query.Throttling;

public static class QueryThrottlingTierExtensions
{
	public static string ToLocalizedString(this QueryThrottlingTier tier, CultureInfo cultureInfo)
	{
		return tier switch
		{
			QueryThrottlingTier.Top => StringResourceManager.GetStringWithCultureInfo(LocStringId.QueryThrottling_Tier_Label_Top, cultureInfo), 
			QueryThrottlingTier.Middle => StringResourceManager.GetStringWithCultureInfo(LocStringId.QueryThrottling_Tier_Label_Middle, cultureInfo), 
			QueryThrottlingTier.Bottom => StringResourceManager.GetStringWithCultureInfo(LocStringId.QueryThrottling_Tier_Label_Bottom, cultureInfo), 
			_ => tier.ToString(), 
		};
	}
}
