using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Throttling;

namespace Microsoft.Office.Server.Search.Query;

internal static class QueryClientTypeUtils
{
	internal static int MaxClientTypeLength = 100;

	private static SearchObjectOwner SystemClientTypeOwner = new SearchObjectOwner(SearchObjectLevel.Ssa);

	internal static List<QueryClientTypeMapping> SystemQueryClientTypeMappings = new List<QueryClientTypeMapping>
	{
		new QueryClientTypeMapping(QueryLogClientType.ObjectModel.ToString(), QueryThrottlingTier.Bottom, SystemClientTypeOwner, 0, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.WebService.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 1, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.UI.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 2, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.Custom.ToString(), QueryThrottlingTier.Bottom, SystemClientTypeOwner, 3, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.CSOM.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 4, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.RSS.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 5, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.Alerts.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 6, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.ObjectModelBackwardsCompatible.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 7, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.AllResultsQuery.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 8, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.PeopleResultsQuery.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 9, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.VideoResultsQuery.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 10, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping("SiteResultsQuery-All", QueryThrottlingTier.Top, SystemClientTypeOwner, 11, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping("SiteResultsQuery-Sites", QueryThrottlingTier.Top, SystemClientTypeOwner, 13, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping("SiteResultsQuery-Docs", QueryThrottlingTier.Top, SystemClientTypeOwner, 12, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.Unknown.ToString(), QueryThrottlingTier.Bottom, SystemClientTypeOwner, 1000, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.ContentSearchHigh.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 14, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.ContentSearchRegular.ToString(), QueryThrottlingTier.Middle, SystemClientTypeOwner, 15, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.CatalogItemReuseQuery.ToString(), QueryThrottlingTier.Middle, SystemClientTypeOwner, 16, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.ContentSearchLow.ToString(), QueryThrottlingTier.Bottom, SystemClientTypeOwner, 17, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.SearchWebPartConfiguration.ToString(), QueryThrottlingTier.Bottom, SystemClientTypeOwner, 18, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.DiscoverySearch.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 19, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.DiscoveryDownloadManager.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 20, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.DocsSharedWithMe.ToString(), QueryThrottlingTier.Middle, SystemClientTypeOwner, 21, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.MyTaskSync.ToString(), QueryThrottlingTier.Middle, SystemClientTypeOwner, 22, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.SEOSiteMapQuery.ToString(), QueryThrottlingTier.Bottom, SystemClientTypeOwner, 23, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.MySiteSecurityTrimmer.ToString(), QueryThrottlingTier.Bottom, SystemClientTypeOwner, 24, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.Monitoring.ToString(), QueryThrottlingTier.Bottom, SystemClientTypeOwner, 25, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.ReportsAndDataResultsQuery.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 26, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.InplaceListSearch.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 27, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.TrendingTagsQuery.ToString(), QueryThrottlingTier.Bottom, SystemClientTypeOwner, 28, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.QueryBoxSkyDrive.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 29, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.QueryBoxSearchLandingPage.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 30, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.SiteSearch.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 31, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.EnterpriseSearchCenter.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 32, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.BasicSearchCenter.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 33, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.SPHomeWeb.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 34, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.DelveAndroidMobile.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 35, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.DelveAppleMobile.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 36, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.DelveWeb.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 37, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.DelveWebTNarrow.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 38, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.DelveWindows.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 39, isSystem: true, isReadOnly: true),
		new QueryClientTypeMapping(QueryLogClientType.OneDriveWeb.ToString(), QueryThrottlingTier.Top, SystemClientTypeOwner, 40, isSystem: true, isReadOnly: true)
	};

	internal static HashSet<int> UIClientTypes = new HashSet<int>
	{
		8, 9, 10, 26, 11, 12, 13, 7, 31, 32,
		33, 35, 36, 37, 38, 39, 40
	};

	internal static HashSet<string> EDiscoveryClientTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		QueryLogClientType.DiscoverySearch.ToString(),
		QueryLogClientType.DiscoveryDownloadManager.ToString()
	};

	internal static Guid BackwardsCompatibleDefaultTenantId = new Guid("6FBCC377-10E7-45E7-BA83-8D4DBC036A21");
}
