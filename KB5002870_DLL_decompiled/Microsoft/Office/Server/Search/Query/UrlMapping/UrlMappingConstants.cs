using System;

namespace Microsoft.Office.Server.Search.Query.UrlMapping;

public static class UrlMappingConstants
{
	public const string DefaultUrl = "defaultUrl";

	public const string ZoneUrl = "zoneUrl";

	public const string StoredProcedure_GetUrlMapping = "proc_MSS_GetUrlMapping";

	public const string StoredProcedure_UpdateUrlMapping = "proc_MSS_AddUrlMapping";

	public const string StoredProcedure_SetUrlMappingCacheUpdateInProgress = "proc_MSS_SetUrlMappingCacheUpdateInProgress";

	public const string ParameterName_TenantId = "TenantId";

	public const string ParameterName_Zone = "Zone";

	public const string ParameterName_UrlHash = "SiteCollectionHash";

	internal const string UrlMapSiteCollectionPropertyName = "UrlMapSiteCollection";

	public static string ParameterName_LastUpdated = "LastUpdated";

	public static string ParameterName_UrlMapping = "UrlMapping";

	public static TimeSpan RefreshInterval = TimeSpan.FromDays(1.0);

	public static TimeSpan CacheUpdateInProgressInterval = TimeSpan.FromMinutes(15.0);

	public static int StateUrlMapCacheUpdateAllowed = 0;

	public static int StateUrlMapCacheUpdateBlocked = 250;
}
