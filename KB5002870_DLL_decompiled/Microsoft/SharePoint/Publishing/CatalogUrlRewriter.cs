using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class CatalogUrlRewriter
{
	private const char termPropertySeperator = '.';

	internal const char urlPropertySeperator = '/';

	private const string contextTokenUpper = "CONTEXT";

	private const string termTokenUpper = "TERM";

	private const string OldPathColumnName = "__AnalyticsPath__";

	private const string CatalogRedirectLink = "Catalog.aspx?Url=";

	internal static readonly string FriendlyUrlFormat = "{0}/[Term.{1}]/{2}";

	internal static readonly string RegularUrlFormat = "{0}/{1}";

	internal static string contextToken = "[Context]";

	internal static string termToken = "Term";

	internal static readonly Regex PropertyReplaceRegex = new Regex("\\[[^[]*\\]", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex HrefPretestRegex = new Regex("href=\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	internal static void RewriteUrls(ResultTableCollection allResults, SPContext currentSPContext, bool replaceLinksWithinResults)
	{
		if (currentSPContext == null && SPContext.Current != null)
		{
			currentSPContext = SPContext.Current;
		}
		if (allResults == null || currentSPContext == null || currentSPContext.Site == null || currentSPContext.Web == null || allResults.Count <= 0)
		{
			ULS.SendTraceTag(927816u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "RewriteUrls:Early return since there was nothing to do.");
			return;
		}
		SPSite site = currentSPContext.Site;
		DateTime utcNow = DateTime.UtcNow;
		if (!PublishingHttpModule.IsSitePublishingSite(site))
		{
			ULS.SendTraceTag(927817u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "RewriteUrls:Skipping. {0} is not a publishing site", site.Url);
			return;
		}
		ULS.SendTraceTag(927818u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "RewriteUrls:Link fix up code was called");
		ICacheManager manager = CacheManagerFactory.GetManager(site, useContextSite: true);
		if (manager == null)
		{
			ULS.SendTraceTag(927819u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "RewriteUrls:Site {0} was not cached", site.Url);
			return;
		}
		ICachedObjectFactory objectFactory = manager.ObjectFactory;
		ICachedArea rootArea = objectFactory.RootArea;
		if (!ShouldResolveUrls(rootArea, null))
		{
			ULS.SendTraceTag(927820u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "RewriteUrls:Early return since there was nothing to do. Catalogs have not been configured for site {0}.", site.Url);
			ULS.SendTraceTag(927821u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "RewriteUrls:Link fix up code finished in {0}ms time", DateTime.UtcNow.Subtract(utcNow).Milliseconds.ToString(NumberFormatInfo.InvariantInfo));
			return;
		}
		SPUserEngagement.WriteLog("XSitePublishing_RewriteUrls", (Dictionary<string, object>)null);
		StringCollection uniqueTableTypes = GetUniqueTableTypes(allResults);
		ICachedArea contextArea = objectFactory.CreateWebFromUrl(currentSPContext.Web.ServerRelativeUrl);
		StringEnumerator enumerator = uniqueTableTypes.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				ResultTable substrateTable;
				List<ResultTable> list = FilterByTableType(allResults, current, out substrateTable);
				Dictionary<string, string> urlMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				RewriteTableUrls(site, substrateTable, rootArea, contextArea, objectFactory, urlMap, replaceLinksWithinResults);
				if (list != null && list.Count > 0)
				{
					foreach (ResultTable item in list)
					{
						RewriteTableUrls(site, item, rootArea, contextArea, objectFactory, urlMap, replaceLinksWithinResults);
					}
					ULS.SendTraceTag(1979098u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "RewriteUrls: Intent tables were found and urls rewritten.");
				}
				else
				{
					ULS.SendTraceTag(1701910u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "RewriteUrls: No intent tables were found when rewriting urls.");
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		ULS.SendTraceTag(927825u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "RewriteUrls:Link fix up code finished in {0}ms time", DateTime.UtcNow.Subtract(utcNow).Milliseconds.ToString(NumberFormatInfo.InvariantInfo));
	}

	internal static void RewriteSubstrateTableUrls(SPSite site, ResultTable resultTable)
	{
		if (site == null || resultTable == null)
		{
			return;
		}
		ICacheManager manager = CacheManagerFactory.GetManager(site);
		if (manager != null)
		{
			ICachedObjectFactory objectFactory = manager.ObjectFactory;
			ICachedArea rootArea = objectFactory.RootArea;
			Dictionary<string, string> urlMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			if (resultTable.QueryRuleId == Guid.Empty)
			{
				RewriteTableUrls(site, resultTable, rootArea, rootArea, objectFactory, urlMap, replaceLinksWithinResults: false);
			}
		}
	}

	private static void RewriteTableUrls(SPSite site, ResultTable resultTable, ICachedArea rootSite, ICachedArea contextArea, ICachedObjectFactory objectFactory, Dictionary<string, string> urlMap, bool replaceLinksWithinResults)
	{
		if (resultTable == null || resultTable.RowCount <= 0)
		{
			return;
		}
		bool flag = resultTable.QueryRuleId == Guid.Empty;
		string friendlyUrlCacheKeyFromContext = CatalogUrlCache.GetFriendlyUrlCacheKeyFromContext();
		bool flag2 = EnsureTableColumn(resultTable, "Path");
		bool flag3 = EnsureTableColumn(resultTable, "spSiteUrl");
		string text = string.Empty;
		if (flag2)
		{
			EnsureTableColumn(resultTable, "__AnalyticsPath__", createIfNotPresent: true);
		}
		foreach (DataRow resultRow in resultTable.ResultRows)
		{
			if (flag2)
			{
				text = (string)resultRow["Path"];
				if (flag)
				{
					if (!RewriteUrl(site, resultTable, resultRow, objectFactory, rootSite, contextArea, friendlyUrlCacheKeyFromContext, urlMap))
					{
						ULS.SendTraceTag(1979099u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "RewriteTableUrls:Url {0} belongs to a connected catalog but could not be rewritten to a friendly url. The Path property for this result will be removed. To see all data for these results, set the 'DoNotOverwriteCatalogPath' property in the KeywordQuery Properties to true.", text);
					}
				}
				else
				{
					string key = text;
					if (urlMap.ContainsKey(key))
					{
						resultRow["Path"] = urlMap[key];
					}
					else
					{
						RewriteUrl(site, resultTable, resultRow, objectFactory, rootSite, contextArea, friendlyUrlCacheKeyFromContext, urlMap);
					}
				}
			}
			if (!replaceLinksWithinResults)
			{
				continue;
			}
			if (string.IsNullOrEmpty(text) && flag3)
			{
				text = (string)resultRow["spSiteUrl"];
			}
			Uri result;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1979100u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "There was no path in the result set that can be used to replace links within content. Links to catalog items will not be fixed up.");
			}
			else if (Uri.TryCreate(text, UriKind.Absolute, out result))
			{
				string text2 = (result.IsDefaultPort ? string.Empty : (":" + result.Port.ToString(CultureInfo.CurrentCulture)));
				text = result.Scheme + Uri.SchemeDelimiter + result.Host + text2;
			}
			foreach (DataColumn column in resultTable.Table.Columns)
			{
				if (!ShouldExcludePropertyForLinkFixup(column.ColumnName) && resultRow[column] is string columnValue)
				{
					resultRow[column] = ReplaceLinksInColumn(site, rootSite, contextArea, column.ColumnName, columnValue, text);
				}
			}
		}
	}

	private static bool RewriteUrl(SPSite site, ResultTable resultTable, DataRow row, ICachedObjectFactory objectFactory, ICachedArea rootSite, ICachedArea contextArea, string requestUrl, Dictionary<string, string> urlMap)
	{
		object obj = row["Path"];
		string text = obj as string;
		string currentCatalogPath = text;
		if (EnsureTableColumn(resultTable, "spsiteUrl") && EnsureTableColumn(resultTable, "Listid"))
		{
			string text2 = row["spsiteUrl"] as string;
			string text3 = row["listid"] as string;
			if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
			{
				currentCatalogPath = text2.ToUpperInvariant() + text3.ToUpperInvariant();
			}
		}
		CachedCatalogInfo cachedCatalogInfo = GetCachedCatalogInfo(rootSite, currentCatalogPath);
		if (cachedCatalogInfo == null)
		{
			ULS.SendTraceTag(927822u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "RewriteUrls:No catalog was configured for this result: {0}.", text);
			return true;
		}
		string text4 = ((cachedCatalogInfo != null) ? cachedCatalogInfo.CatalogUrlTemplate : string.Empty);
		if (string.IsNullOrEmpty(text4))
		{
			ULS.SendTraceTag(927823u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "RewriteUrls:Did not find a template to rewrite {0}. Skipping...", text);
			return true;
		}
		ICachedArea cachedArea = null;
		if (string.Compare(cachedCatalogInfo.NavWebUrlCacheId, contextToken, StringComparison.OrdinalIgnoreCase) != 0)
		{
			cachedArea = objectFactory.CreateWebFromUrl(cachedCatalogInfo.NavWebUrlCacheId);
		}
		string resolvedUrl = GetResolvedUrl(site, (cachedArea == null) ? contextArea : cachedArea, row, text4, cachedCatalogInfo.NavWebUrlCacheId);
		bool flag = !string.IsNullOrEmpty(resolvedUrl);
		if (flag)
		{
			string text5 = site.MakeFullUrl(resolvedUrl);
			ULS.SendTraceTag(927824u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "RewriteUrls:Found Path. Replacing {0} with {1}", text, text5);
			if (EnsureTableColumn(resultTable, "__AnalyticsPath__"))
			{
				row["__AnalyticsPath__"] = text;
			}
			row["Path"] = text5;
			if (string.Compare(text5, requestUrl, StringComparison.OrdinalIgnoreCase) == 0 && CatalogSearchContext.Current.GetContextValue(CatalogSearchContext.LogAnalyticsForCatalogPage) == bool.TrueString)
			{
				StoreUrlForAnalytics(row);
			}
			if (!urlMap.ContainsKey(text))
			{
				urlMap.Add(text, text5);
			}
		}
		else
		{
			row["Path"] = string.Empty;
			if (!urlMap.ContainsKey(text))
			{
				urlMap.Add(text, string.Empty);
			}
		}
		return flag;
	}

	private static string ReplaceLinksInColumn(SPSite site, ICachedArea rootSite, ICachedArea contextArea, string columnName, string columnValue, string domainName)
	{
		if (string.IsNullOrEmpty(columnValue))
		{
			return string.Empty;
		}
		if (!HrefPretestRegex.IsMatch(columnValue))
		{
			ULS.SendTraceTag(1979101u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ReplaceLinksInColumn: Early return. search result {0} does not contain links", columnName);
			return columnValue;
		}
		bool containsFurls = TaxonomyNavUrlFixup.HtmlContainsFurls(columnValue);
		ULS.SendTraceTag(1979102u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ReplaceLinksInColumn: Replacing links in {0}.", columnName);
		string linkRedirectUrl = SPUtility.ConcatUrls(contextArea.Url, SPUtility.ConcatUrls(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, "Catalog.aspx?Url="));
		return TaxonomyNavUrlFixup.RewriteUrlsInHtml(columnValue, delegate(string oldUrl)
		{
			if (oldUrl.StartsWith(CommonUtilities.EnsureEndsWithPathSeparator(site.Url), StringComparison.OrdinalIgnoreCase))
			{
				return oldUrl;
			}
			string text = oldUrl;
			if (oldUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				if (string.IsNullOrEmpty(domainName))
				{
					return oldUrl;
				}
				text = CommonUtilities.ConcatUrls(domainName, oldUrl);
			}
			if (ShouldResolveUrls(rootSite, text))
			{
				return linkRedirectUrl + SPHttpUtility.UrlKeyValueEncode(text);
			}
			return containsFurls ? ReplaceFurlsInColumn(site, contextArea, text) : oldUrl;
		});
	}

	private static string ReplaceFurlsInColumn(SPSite site, ICachedArea contextArea, string url)
	{
		if (string.IsNullOrEmpty(url) || contextArea == null)
		{
			return url;
		}
		if (TaxonomyNavUrlFixup.TryParseFixupUrl(url, out var _, out var _, out var termId, out var _, out var _))
		{
			CachedAreaLookupBase cachedAreaLookup = new CachedAreaLookupBase(site, contextArea);
			NavigationTerm navigationTerm = TaxonomyNavigation.FindFirstFriendlyUrlWithTermId(cachedAreaLookup, termId, includeInheritedSettings: true, enableExclusions: false);
			if (navigationTerm != null)
			{
				ULS.SendTraceTag(1979103u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ReplaceFurlsInColumn: Found friendly url links in catalog content {0}.", url);
				return SPUtility.ConcatUrls(contextArea.Url, navigationTerm.GetWebRelativeFriendlyUrl());
			}
		}
		return url;
	}

	private static bool EnsureTableColumn(ResultTable resultTable, string columnName, bool createIfNotPresent = false)
	{
		if (resultTable == null || resultTable.Table.Columns == null)
		{
			return false;
		}
		if (resultTable.Table.Columns.Contains(columnName))
		{
			return true;
		}
		if (createIfNotPresent)
		{
			resultTable.AddColumn(columnName);
			DataColumn dataColumn = resultTable.Table.Columns[columnName];
			return dataColumn != null;
		}
		return false;
	}

	private static StringCollection GetUniqueTableTypes(ResultTableCollection allResults)
	{
		StringCollection stringCollection = new StringCollection();
		foreach (ResultTable nonInterleavedResultTable in allResults.GetNonInterleavedResultTables())
		{
			if (!stringCollection.Contains(nonInterleavedResultTable.TableType))
			{
				stringCollection.Add(nonInterleavedResultTable.TableType);
			}
		}
		return stringCollection;
	}

	internal static bool StoreUrlForAnalytics(DataRow resultRow)
	{
		if (resultRow == null)
		{
			return false;
		}
		DataColumnCollection columns = resultRow.Table.Columns;
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		string input = string.Empty;
		string usageAnalyticsId = string.Empty;
		if (columns.Contains("SiteId"))
		{
			text3 = resultRow["SiteId"] as string;
		}
		if (columns.Contains("Path"))
		{
			text2 = resultRow["Path"] as string;
		}
		if (columns.Contains("__AnalyticsPath__"))
		{
			text = resultRow["__AnalyticsPath__"] as string;
		}
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
		{
			return false;
		}
		if (columns.Contains("WebId"))
		{
			input = resultRow["WebId"] as string;
		}
		if (columns.Contains("UsageAnalyticsId"))
		{
			usageAnalyticsId = resultRow["UsageAnalyticsId"] as string;
		}
		UsageAnalyticsInfo usageAnalyticsInfo = new UsageAnalyticsInfo();
		usageAnalyticsInfo.OriginalUrl = text;
		usageAnalyticsInfo.UsageAnalyticsId = usageAnalyticsId;
		if (Guid.TryParse(text3, out var result))
		{
			usageAnalyticsInfo.SiteId = result;
		}
		if (Guid.TryParse(input, out var result2))
		{
			usageAnalyticsInfo.WebId = result2;
		}
		return CatalogUrlCache.Add(text2, usageAnalyticsInfo);
	}

	private static List<ResultTable> FilterByTableType(ResultTableCollection allResults, string rtype, out ResultTable substrateTable)
	{
		substrateTable = null;
		if (allResults == null)
		{
			return null;
		}
		IEnumerable<ResultTable> enumerable = ((!allResults.Properties.ContainsKey("EnableInterleaving") || !(bool)allResults.Properties["EnableInterleaving"] || allResults.AlreadyInterleaved) ? allResults.Filter("TableType", rtype) : allResults.FilterEnumerator("TableType", rtype));
		if (enumerable != null)
		{
			List<ResultTable> list = new List<ResultTable>();
			{
				foreach (ResultTable item in enumerable)
				{
					if (item != null && item.RowCount > 0)
					{
						_ = item.QueryRuleId;
						if (item.QueryRuleId != Guid.Empty)
						{
							list.Add(item);
							continue;
						}
						ULS.SendTraceTag(1074645u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "RewriteUrls-ShouldProcessTable: Found table without an intent id");
						substrateTable = item;
					}
				}
				return list;
			}
		}
		return null;
	}

	private static string GetTermPathUrl(SPSite currentSite, ICachedArea currentArea, Guid resultTermId, out string viewUrl)
	{
		viewUrl = string.Empty;
		if (currentArea == null)
		{
			return string.Empty;
		}
		if (currentSite == null || currentSite.ID != currentArea.ObjectFactory.CacheManager.SiteId)
		{
			return string.Empty;
		}
		if (resultTermId == Guid.Empty)
		{
			ULS.SendTraceTag(5804577u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "RewriteUrls-GetTermPathUrl: resultTermId is empty, we probably do not have Navigation Hierarchy. Trying to fetch proper TermId...");
			resultTermId = GetFriendlyNavigationTermId(TaxonomyNavigationContext.Current);
		}
		if (resultTermId != Guid.Empty)
		{
			CachedAreaLookupBase cachedAreaLookup = new CachedAreaLookupBase(currentSite, currentArea);
			using (TaxonomyNavigation.BeginElevationRemovingCsomRestrictions())
			{
				NavigationTerm navigationTerm = TaxonomyNavigation.FindFirstFriendlyUrlWithTermId(cachedAreaLookup, resultTermId, includeInheritedSettings: true, enableExclusions: false);
				if (navigationTerm != null)
				{
					navigationTerm = navigationTerm.GetWithNewView(delegate(NavigationTermSetView view)
					{
						view.SetAllExclusions(enabled: true);
					});
					if (navigationTerm.View.IsVisibleInView(navigationTerm))
					{
						viewUrl = navigationTerm.View.ServerRelativeWebUrl;
						return navigationTerm.GetWebRelativeFriendlyUrl();
					}
				}
			}
		}
		ULS.SendTraceTag(5804578u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "RewriteUrls-GetTermPathUrl: Path URL for current NavigationTerm could not be obtained, rewriting to friendly URL will not be successful.");
		return string.Empty;
	}

	private static Guid GetFriendlyNavigationTermId(TaxonomyNavigationContext navigationContext)
	{
		if (navigationContext == null)
		{
			ULS.SendTraceTag(5804579u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "RewriteUrls-GetFriendlyNavigationTermId: TaxonomyNavigationContext is null, returning with empty Guid.");
			return Guid.Empty;
		}
		NavigationTerm friendlyUrlTerm = navigationContext.FriendlyUrlTerm;
		if (friendlyUrlTerm != null)
		{
			ULS.SendTraceTag(5804608u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "RewriteUrls-GetFriendlyNavigationTermId: Friendly NavigationTerm was found in current TaxonomyNavigationContext, we are in sync mode from CBS.");
			return friendlyUrlTerm.Id;
		}
		if (HttpContext.Current == null || HttpContext.Current.Request == null)
		{
			ULS.SendTraceTag(5804609u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "RewriteUrls-GetFriendlyNavigationTermId: HttpContext.Current or HttpContext.Current.Request is null, returning with empty Guid.");
			return Guid.Empty;
		}
		HttpUrlBuilder builder = null;
		if (!HttpUrlBuilder.TryCreate(HttpContext.Current.Request.UrlReferrer, out builder))
		{
			ULS.SendTraceTag(5804610u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "RewriteUrls-GetFriendlyNavigationTermId: Creating HttpUrlBuilder instance from Url: {0} was not successful, returning with empty Guid.", new object[1] { HttpContext.Current.Request.UrlReferrer }));
			return Guid.Empty;
		}
		if (!TaxonomyNavigation.IsFriendlyUrlCandidate(builder))
		{
			ULS.SendTraceTag(5804611u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "RewriteUrls-GetFriendlyNavigationTermId: Url in requestUrlBuilder: {0} is not a friendly URL, returning with empty Guid.", new object[1] { builder }));
			return Guid.Empty;
		}
		string[] catalogUrlSegments = null;
		SPSite val = null;
		if (SPContext.Current == null || (val = SPContext.Current.Site) == null)
		{
			ULS.SendTraceTag(5804612u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "RewriteUrls-GetFriendlyNavigationTermId: Current SPContext is null or there is no Site in request context, term id will not be obtained, returning with empty Guid.");
			return Guid.Empty;
		}
		if (!TaxonomyNavigation.TryParseFriendlyUrlInternal(val, builder, out friendlyUrlTerm, out catalogUrlSegments, out var _))
		{
			if (friendlyUrlTerm != null)
			{
				TaxonomyNavigationContext.Current.SetNavigationTerm(friendlyUrlTerm, catalogUrlSegments);
				return friendlyUrlTerm.Id;
			}
			ULS.SendTraceTag(5804613u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "RewriteUrls-GetFriendlyNavigationTermId: Could not retrieve the Friendly Navigation Term from TaxonomyNavigation.TryParseFriendlyUrlInternal, returning with empty Guid.");
			return Guid.Empty;
		}
		if (friendlyUrlTerm != null)
		{
			TaxonomyNavigationContext.Current.SetNavigationTerm(friendlyUrlTerm, catalogUrlSegments);
			return friendlyUrlTerm.Id;
		}
		return Guid.Empty;
	}

	private static string GetResolvedUrl(SPSite site, ICachedArea currentArea, DataRow resultRow, string urlTemplate, string connectedWebUrl)
	{
		if (string.IsNullOrEmpty(urlTemplate) || resultRow == null)
		{
			return string.Empty;
		}
		bool isValidUrl = true;
		string currentAreaUrl = string.Empty;
		if (currentArea != null && site != null)
		{
			currentAreaUrl = site.MakeFullUrl(currentArea.Url).Trim('/');
		}
		string serverRelativeFurlWebUrl = string.Empty;
		string text = PropertyReplaceRegex.Replace(urlTemplate.Trim(), delegate(Match match)
		{
			string text2 = match.Value.Trim('[').Trim(']');
			if (string.IsNullOrEmpty(text2))
			{
				return string.Empty;
			}
			string[] array = text2.Split('.');
			string text3 = string.Empty;
			switch (array[0].ToUpperInvariant())
			{
			case "CONTEXT":
				if (!string.IsNullOrEmpty(currentAreaUrl))
				{
					text3 = currentAreaUrl;
				}
				else
				{
					isValidUrl = false;
				}
				break;
			case "TERM":
			{
				string text5 = array[1];
				Guid resultTermId = Guid.Empty;
				if (resultRow.Table.Columns.Contains(text5))
				{
					resultTermId = GetTermGuid(resultRow[text5] as string);
				}
				text3 = GetTermPathUrl(site, currentArea, resultTermId, out serverRelativeFurlWebUrl).Trim('/');
				if (string.IsNullOrEmpty(text3))
				{
					isValidUrl = false;
				}
				break;
			}
			default:
			{
				string text4 = array[0];
				object obj = null;
				if (resultRow.Table.Columns.Contains(text4))
				{
					obj = resultRow[text4];
					ULS.SendTraceTag(1979104u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "RewriteUrls-GetResolvedUrl: Found value for {0} when rewriting search results in {1}.", text4, currentAreaUrl);
				}
				if (obj == null)
				{
					ULS.SendTraceTag(927827u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "RewriteUrls-GetResolvedUrl: Could not find a value for {0} when rewriting search results in {1}.", text4, currentAreaUrl);
					isValidUrl = false;
				}
				else
				{
					ULS.SendTraceTag(1618244u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "RewriteUrls-GetResolvedUrl: Found value {0} for {1} when rewriting search results in {2}", text3, text4, currentAreaUrl);
					text3 = obj.ToString();
					if (AutoCreatedPropertyUtils.IsTaxonomyProperty(text4))
					{
						Dictionary<string, List<KeyValuePair<string, string>>> dictionary = SearchUtilities.ParseTaxonomyProperty(text3);
						if (dictionary != null && dictionary.ContainsKey(SearchUtilities.TaxonomyLabelValuePrefix))
						{
							text3 = dictionary[SearchUtilities.TaxonomyLabelValuePrefix][0].Value;
						}
					}
				}
				break;
			}
			}
			return text3.Trim();
		});
		if (!string.IsNullOrWhiteSpace(serverRelativeFurlWebUrl) && isValidUrl && string.Compare(serverRelativeFurlWebUrl, connectedWebUrl, StringComparison.OrdinalIgnoreCase) != 0 && text.IndexOf(CommonUtilities.EnsureEndsWithPathSeparator(connectedWebUrl), StringComparison.OrdinalIgnoreCase) == 0)
		{
			text = CommonUtilities.ConcatUrls(serverRelativeFurlWebUrl, text.Substring(connectedWebUrl.Length));
		}
		if (!isValidUrl)
		{
			return string.Empty;
		}
		return text;
	}

	internal static bool ShouldResolveUrls(ICachedArea cachedArea, string currentCatalogPath)
	{
		if (cachedArea != null && cachedArea.CatalogSettingsCache != null && cachedArea.CatalogSettingsCache.Count > 0)
		{
			if (!string.IsNullOrEmpty(currentCatalogPath))
			{
				return GetCachedCatalogInfo(cachedArea, currentCatalogPath) != null;
			}
			return true;
		}
		return false;
	}

	private static Guid GetTermGuid(string searchValue)
	{
		Guid result = Guid.Empty;
		if (string.IsNullOrEmpty(searchValue))
		{
			return result;
		}
		Dictionary<string, List<KeyValuePair<string, string>>> dictionary = SearchUtilities.ParseTaxonomyProperty(searchValue);
		if (dictionary != null && dictionary.ContainsKey(SearchUtilities.TaxonomyLabelValuePrefix))
		{
			List<KeyValuePair<string, string>> list = dictionary[SearchUtilities.TaxonomyLabelValuePrefix];
			if (list.Count <= 0)
			{
				ULS.SendTraceTag(1864642u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "RewriteUrls-GetTermGuid: No tagged terms were found when parsing the taxonomy field value: {0}.", searchValue);
			}
			else
			{
				if (list.Count > 1)
				{
					ULS.SendTraceTag(1864643u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "RewriteUrls-GetTermGuid: There were too many values in the term property: {0}. Only the first one will be used.", searchValue);
				}
				if (!Guid.TryParse(list[0].Key, out result))
				{
					ULS.SendTraceTag(1864644u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "RewriteUrls-GetTermGuid: Term Guid {0} in taxonomy field value {1} is not a valid guid.", list[0].Key, searchValue);
					result = Guid.Empty;
				}
			}
		}
		return result;
	}

	private static bool ShouldExcludePropertyForLinkFixup(string managedProperty)
	{
		bool flag = AutoCreatedPropertyUtils.IsAutoCreatedManagedProperty(managedProperty);
		string strA = (flag ? AutoCreatedPropertyUtils.GetFieldTypeAbbrevationFromManagedPropertyName(managedProperty) : string.Empty);
		if (!SearchUtilities.ExcludedPropertyNames.Contains(managedProperty) && string.Compare(managedProperty, "Path", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(managedProperty, "__AnalyticsPath__", StringComparison.OrdinalIgnoreCase) != 0)
		{
			if (flag && string.Compare(strA, "TEXT", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(strA, "HTML", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(strA, "LINK", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(strA, "URLH", StringComparison.OrdinalIgnoreCase) != 0)
			{
				return string.Compare(strA, "MTXT", StringComparison.OrdinalIgnoreCase) != 0;
			}
			return false;
		}
		return true;
	}

	internal static CachedCatalogInfo GetCachedCatalogInfo(ICachedArea cachedArea, string currentCatalogPath)
	{
		if (cachedArea == null || string.IsNullOrEmpty(currentCatalogPath))
		{
			return null;
		}
		if (cachedArea.CatalogSettingsCache != null && cachedArea.CatalogSettingsCache.Count > 0 && cachedArea.CatalogSettingsCache.ContainsKey(currentCatalogPath))
		{
			return cachedArea.CatalogSettingsCache[currentCatalogPath];
		}
		if (cachedArea.CatalogSettingsCache != null && cachedArea.CatalogSettingsCache.Count > 0)
		{
			foreach (string key in cachedArea.CatalogSettingsCache.Keys)
			{
				CachedCatalogInfo cachedCatalogInfo = cachedArea.CatalogSettingsCache[key];
				if (currentCatalogPath.StartsWith(CommonUtilities.EnsureEndsWithPathSeparator(cachedCatalogInfo.CatalogUrl), StringComparison.OrdinalIgnoreCase))
				{
					return cachedCatalogInfo;
				}
			}
		}
		return null;
	}

	internal static List<string> GetCatalogPropertiesToRetrieve(SPContext currentSPContext)
	{
		if (currentSPContext == null && SPContext.Current != null)
		{
			currentSPContext = SPContext.Current;
		}
		if (currentSPContext == null || currentSPContext.Site == null || currentSPContext.Web == null)
		{
			ULS.SendTraceTag(2232402u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetCatalogPropertiesToRetrieve:Early return since there was nothing to do.");
			return null;
		}
		SPSite site = currentSPContext.Site;
		if (!PublishingHttpModule.IsSitePublishingSite(site))
		{
			ULS.SendTraceTag(2232403u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetCatalogPropertiesToRetrieve:Skipping. {0} is not a publishing site", site.Url);
			return null;
		}
		ICacheManager managerNoRefresh = CacheManagerFactory.GetManagerNoRefresh(site);
		if (managerNoRefresh == null)
		{
			ULS.SendTraceTag(2232404u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetCatalogPropertiesToRetrieve:Site {0} was not cached", site.Url);
			return null;
		}
		return GetCatalogPropertiesFromCacheManager(managerNoRefresh);
	}

	internal static List<string> GetCatalogPropertiesToRetrieve(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		ICacheManager manager = CacheManagerFactory.GetManager(site);
		if (manager == null)
		{
			ULS.SendTraceTag(2413210u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetCatalogPropertiesToRetrieve:Site {0} was not cached", site.Url);
			return null;
		}
		return GetCatalogPropertiesFromCacheManager(manager);
	}

	private static List<string> GetCatalogPropertiesFromCacheManager(ICacheManager cacheManager)
	{
		ICachedObjectFactory objectFactory = cacheManager.ObjectFactory;
		ICachedArea rootArea = objectFactory.RootArea;
		return rootArea.CatalogQueryProperties;
	}
}
