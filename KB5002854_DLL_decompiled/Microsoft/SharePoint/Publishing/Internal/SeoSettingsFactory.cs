namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class SeoSettingsFactory
{
	private const string SeoSettingsDictionaryKey = "SEOSettingsCache";

	private const string IndividualSEOSettingsDictionaryKey = "SEOSettings";

	private const string ElevatedSiteDictionaryKeyModifier = "Elevated";

	private SeoSettingsFactory()
	{
	}

	internal static SeoSettings CreateSeoSettings(SPSite site)
	{
		return new SeoSettings(site);
	}

	internal static SeoSettings CreateSeoSettings(SPSite site, SPContext spContext)
	{
		return new SeoSettings(site, spContext);
	}
}
