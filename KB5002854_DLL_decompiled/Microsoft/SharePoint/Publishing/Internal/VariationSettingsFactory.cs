using System.Collections.Generic;
using System.Web;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class VariationSettingsFactory
{
	private const string VariationSettingsDictionaryKey = "VariationSettingsCache";

	private const string IndividualVariationSettingsDictionaryKey = "VariationSettings";

	private const string ElevatedSiteDictionaryKeyModifier = "Elevated";

	private VariationSettingsFactory()
	{
	}

	internal static VariationSettings CreateVariationSettings(SPSite site)
	{
		return new VariationSettings(site, siteNeedsToBeDisposed: false);
	}

	internal static VariationSettings CreateVariationSettings(string requestUrl, bool elevatedSite)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		VariationSettings variationSettings = null;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			return GetCachedVariationSettings(requestUrl, elevatedSite, current);
		}
		SPSite site = new SPSite(requestUrl);
		return new VariationSettings(site, siteNeedsToBeDisposed: true);
	}

	private static VariationSettings GetCachedVariationSettings(string requestUrl, bool elevatedSite, HttpContext httpContext)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		Dictionary<string, VariationSettings> dictionary = EnsureVariationSettingsDictionaryStoredInCache(httpContext);
		string key = GenerateDictionaryKey(requestUrl, elevatedSite);
		dictionary.TryGetValue(key, out var value);
		if (value != null)
		{
			return value;
		}
		SPSite site = new SPSite(requestUrl);
		return dictionary[key] = new VariationSettings(site, siteNeedsToBeDisposed: false);
	}

	private static Dictionary<string, VariationSettings> EnsureVariationSettingsDictionaryStoredInCache(HttpContext httpContext)
	{
		Dictionary<string, VariationSettings> dictionary = httpContext.Items["VariationSettingsCache"] as Dictionary<string, VariationSettings>;
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, VariationSettings>();
			httpContext.Items["VariationSettingsCache"] = dictionary;
		}
		return dictionary;
	}

	private static string GenerateDictionaryKey(string requestUrl, bool elevatedSite)
	{
		string text = "VariationSettings" + requestUrl;
		if (elevatedSite)
		{
			text = "Elevated" + text;
		}
		return text.ToUpperInvariant();
	}

	internal static void CleanupCachedVariationSettings()
	{
		HttpContext current = HttpContext.Current;
		if (current == null || !(current.Items["VariationSettingsCache"] is Dictionary<string, VariationSettings> dictionary))
		{
			return;
		}
		foreach (VariationSettings value in dictionary.Values)
		{
			value.Close(closeSite: true);
		}
		dictionary.Clear();
		current.Items["VariationSettingsCache"] = null;
	}
}
