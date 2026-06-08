using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class CacheProfileFactory
{
	internal const int InheritCacheProfileId = -1;

	internal const string CacheProfileListId = "__CacheProfileListId";

	private static bool useCacheProfileOverrides;

	public static bool UseCacheProfileOverrides
	{
		get
		{
			return useCacheProfileOverrides;
		}
		set
		{
			useCacheProfileOverrides = value;
		}
	}

	public static bool UsingWebAppSettingOverrides => CacheProfile.UsingWebAppSettingOverrides;

	public static ICacheProfile GetCacheProfile(SPSite site, string cacheProfileUrl)
	{
		return CacheProfile.GetCacheProfile(site, cacheProfileUrl);
	}

	public static ICacheProfile GetCacheProfile(SPSite site, int profileId)
	{
		return CacheProfile.GetCacheProfile(site, profileId);
	}

	public static Dictionary<string, ICacheProfile>.ValueCollection GetCacheProfiles(SPSite site)
	{
		return CacheProfile.InternalGetCacheProfiles(site).Values;
	}

	public static void LoadStaticCacheProfiles(Hashtable webConfigSettings)
	{
		CacheProfile.LoadStaticCacheProfiles(webConfigSettings);
	}

	public static int GetCacheProfileIdFromUrl(SPSite site, string cacheProfileUrl)
	{
		return CacheProfile.GetCacheProfileIdFromUrl(site, cacheProfileUrl);
	}
}
