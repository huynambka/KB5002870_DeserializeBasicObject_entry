using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Publishing.WebServices;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal class SearchChangeLogGeneratorJobDefinition : SPJobDefinition
{
	internal class NavigationEnabledWeb
	{
		public Guid PartitionId;

		public int TermSetId;

		public Guid WebId;
	}

	internal class NavigationEnabledSite : IDisposable
	{
		private const string LocalCustomPropertyNameForChangeTime = "_Sys_ChangeTime";

		public string SiteUrl;

		public Guid SiteId;

		public List<NavigationEnabledWeb> NavigationWebs;

		private SPSite siteForSession;

		private Dictionary<Guid, TermStore> termStores;

		private TaxonomySession session;

		private bool isDisposed;

		internal SPSite SiteForSession
		{
			get
			{
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Expected O, but got Unknown
				if (siteForSession == null)
				{
					siteForSession = new SPSite(SiteId, SPUserToken.SystemAccount);
				}
				return siteForSession;
			}
		}

		internal Dictionary<Guid, TermStore> TermStores
		{
			get
			{
				if (termStores == null)
				{
					termStores = new Dictionary<Guid, TermStore>();
					foreach (TermStore termStore in Session.TermStores)
					{
						termStores[termStore.PartitionId] = termStore;
					}
				}
				return termStores;
			}
		}

		internal TaxonomySession Session
		{
			get
			{
				if (session == null)
				{
					session = TaxonomyNavigation.CreateTaxonomySessionForEdit(SiteForSession.RootWeb);
				}
				return session;
			}
		}

		internal void UpdateAll()
		{
			Dictionary<Guid, TermStore> dictionary = new Dictionary<Guid, TermStore>();
			if (TermStores == null)
			{
				return;
			}
			foreach (NavigationEnabledWeb navigationWeb in NavigationWebs)
			{
				TermStore termStore = TermStores[navigationWeb.PartitionId];
				bool shouldRevert = false;
				termStore.RunWithElevation(ref shouldRevert);
				try
				{
					SharedTermSet termSet = termStore.DataAccessManager.GetTermSet(navigationWeb.TermSetId);
					TermSet termSet2 = TermSet.TryCreateTermSet(termSet, termStore);
					if (termSet2 != null)
					{
						termSet2.SetCustomProperty("_Sys_ChangeTime", DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
						if (!dictionary.ContainsKey(navigationWeb.PartitionId))
						{
							dictionary.Add(navigationWeb.PartitionId, termSet2.TermStore);
						}
					}
				}
				finally
				{
					if (shouldRevert)
					{
						termStore.RevertElevation();
					}
				}
			}
			foreach (TermStore value in dictionary.Values)
			{
				value.CommitAll();
			}
		}

		public void Dispose()
		{
			DisposeAll();
		}

		private void DisposeAll()
		{
			if (!isDisposed)
			{
				if (siteForSession != null)
				{
					siteForSession.Dispose();
					siteForSession = null;
				}
				if (session != null)
				{
					session = null;
				}
			}
			isDisposed = true;
		}
	}

	internal class NavigationEnabledSites : IDisposable
	{
		private const int TermSetsBatchSize = 10000;

		public Dictionary<Guid, NavigationEnabledSite> Sites = new Dictionary<Guid, NavigationEnabledSite>();

		private bool isDisposed;

		private List<Guid> SiteIds { get; set; }

		private Dictionary<Guid, RecentlyCrawledSiteInfo> CrawledSites { get; set; }

		public NavigationEnabledSites(List<RecentlyCrawledSiteInfo> crawledSites)
		{
			if (crawledSites != null)
			{
				CrawledSites = crawledSites.ToDictionary((RecentlyCrawledSiteInfo siteInfo) => siteInfo.SiteId);
				SiteIds = crawledSites.Select((RecentlyCrawledSiteInfo siteInfo) => siteInfo.SiteId).ToList();
				Initialize();
			}
		}

		public void Dispose()
		{
			checked
			{
				if (!isDisposed)
				{
					int num = 0;
					int num2 = 0;
					if (Sites != null)
					{
						foreach (NavigationEnabledSite value in Sites.Values)
						{
							num++;
							if (value != null)
							{
								try
								{
									value.Dispose();
									num2++;
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(1585736u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "NavigationEnabledSites.Dispose : Failed with exception {0}", ex);
								}
							}
						}
					}
					ULSTraceLevel level = ((num == num2) ? ULSTraceLevel.Verbose : ULSTraceLevel.Medium);
					ULS.SendTraceTag(1585737u, ULSCat.msoulscat_CMS_Publishing, level, "NavigationEnabledSites.Dispose : {0} sites {1} disposed", num, num2);
				}
				isDisposed = true;
			}
		}

		private void Initialize()
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			foreach (MetadataWebServiceApplicationProxy proxy in MetadataWebServiceApplicationProxy.GetProxies())
			{
				if ((int)((SPPersistedObject)proxy).Status != 0)
				{
					continue;
				}
				List<DataAccessManager.TermSetCustomProperties> allNavigationTermSets = GetAllNavigationTermSets(proxy);
				foreach (DataAccessManager.TermSetCustomProperties item in allNavigationTermSets)
				{
					if (item == null)
					{
						continue;
					}
					Guid guid = Guid.Parse(item.CustomProperties["_Sys_Nav_AttachedWeb_SiteId"]);
					Guid webId = Guid.Parse(item.CustomProperties["_Sys_Nav_AttachedWeb_WebId"]);
					if (CrawledSites.ContainsKey(guid))
					{
						RecentlyCrawledSiteInfo recentlyCrawledSiteInfo = CrawledSites[guid];
						string text = recentlyCrawledSiteInfo.SiteUrl.ToUpperInvariant();
						if (!Sites.ContainsKey(guid))
						{
							Sites[guid] = new NavigationEnabledSite();
							Sites[guid].SiteUrl = text;
							Sites[guid].SiteId = guid;
							Sites[guid].NavigationWebs = new List<NavigationEnabledWeb>();
						}
						NavigationEnabledWeb navigationEnabledWeb = new NavigationEnabledWeb();
						navigationEnabledWeb.TermSetId = item.TermSetId;
						navigationEnabledWeb.WebId = webId;
						navigationEnabledWeb.PartitionId = item.PartitionId;
						Sites[guid].NavigationWebs.Add(navigationEnabledWeb);
						ULS.SendTraceTag(1585738u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Initialize : Site Collection Url = '{0}'. New  NavigationEnabledWeb added to the list. webId = '{1}', TermSet Id = '{2}'", text, navigationEnabledWeb.WebId, navigationEnabledWeb.TermSetId);
					}
				}
			}
		}

		private List<DataAccessManager.TermSetCustomProperties> GetAllNavigationTermSets(MetadataWebServiceApplicationProxy taxonomyProxy)
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Expected O, but got Unknown
			List<DataAccessManager.TermSetCustomProperties> list = new List<DataAccessManager.TermSetCustomProperties>();
			List<DataAccessManager.TermSetCustomProperties> list2 = null;
			if (SiteIds == null || SiteIds.Count <= 0)
			{
				return list;
			}
			foreach (Guid siteId in SiteIds)
			{
				list2 = null;
				RecentlyCrawledSiteInfo recentlyCrawledSiteInfo = CrawledSites[siteId];
				if (recentlyCrawledSiteInfo == null)
				{
					ULS.SendTraceTag(4298693u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetAllNavigationTermSets : Nothing was crawled for site {0}", siteId);
					break;
				}
				DataAccessManager dataAccessManager = new DataAccessManager(taxonomyProxy, recentlyCrawledSiteInfo.SiteSubscriptionId);
				int startId = 0;
				int endId = 0;
				int num = 0;
				int num2 = 0;
				do
				{
					IL_0095:
					try
					{
						SPMonitoredScope val = new SPMonitoredScope("SearchAllTermSetsByProperty", 5000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
						try
						{
							list2 = dataAccessManager.SearchAllTermSetsByProperty("_Sys_Nav_AttachedWeb_SiteId", siteId.ToString(), 100, startId, out endId);
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
					catch (TermStoreOperationException ex)
					{
						bool flag = false;
						ULSTraceLevel level = ULSTraceLevel.Medium;
						num2 = checked(num2 + 1);
						if (num2 > 3)
						{
							level = ULSTraceLevel.Unexpected;
							flag = true;
						}
						ULS.SendTraceTag(1585739u, ULSCat.msoulscat_CMS_Publishing, level, "GetAllNavigationTermSets : SearchAllTermSetsByProperty unsuccessful due to exception {0}. Retry Count = {1}", ex, num2);
						if (flag)
						{
							throw;
						}
						goto IL_012e;
					}
					goto IL_0136;
					IL_012e:
					if (num2 < 3)
					{
						goto IL_0095;
					}
					goto IL_0136;
					IL_0136:
					startId = endId;
					if (list2 != null && list2.Count > 0)
					{
						num = list2.Count;
						list.AddRange(list2);
					}
				}
				while (num == 100);
			}
			ULS.SendTraceTag(1585740u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetAllNavigationTermSets : Obtained '{0}' navigation term sets.", list.Count);
			return list;
		}
	}

	internal class TaxonomyNavTreeNodeList
	{
		public List<NavigationTerm> Nodes = new List<NavigationTerm>();
	}

	internal class NavigationNodesLookUp
	{
		private const string LocalCustomPropertyNameForChangeTime = "_Sys_ChangeTime";

		private NavigationEnabledSite navigationSite;

		private Dictionary<string, TaxonomyNavTreeNodeList> navigationNodes = new Dictionary<string, TaxonomyNavTreeNodeList>();

		private Dictionary<TermStore, bool> navigationTermStores = new Dictionary<TermStore, bool>();

		public NavigationNodesLookUp(NavigationEnabledSite navigationEnabledSite)
		{
			navigationSite = navigationEnabledSite;
			Initialize();
		}

		private void Initialize()
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Expected O, but got Unknown
			SPSite val = new SPSite(navigationSite.SiteId);
			try
			{
				foreach (NavigationEnabledWeb navigationWeb in navigationSite.NavigationWebs)
				{
					IDictionary<string, NavigationTerm> dictionary = null;
					int num = 0;
					SPMonitoredScope val2 = new SPMonitoredScope("NavigationNodesLookUp::Initialize", 5000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
					try
					{
						dictionary = FriendlyUrlCrawlerService.GetNavigationTermsByFriendlyUrlWithRetry(val, navigationWeb.WebId);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
					if (dictionary != null && dictionary.Count > 0)
					{
						num = dictionary.Count;
						foreach (KeyValuePair<string, NavigationTerm> item in dictionary)
						{
							NavigationTerm value = item.Value;
							ULS.SendTraceTag(1585741u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "NavigationNodesLookUp::Initialize() : NavTreeNode Type = '{0}'", value.LinkType);
							if (value.LinkType != NavigationLinkType.FriendlyUrl)
							{
								continue;
							}
							HttpUrlBuilder resolvedTargetUrlBuilder = value.GetResolvedTargetUrlBuilder(HttpUrlQueryBuilder.FromStringWithNull(string.Empty), null);
							if (resolvedTargetUrlBuilder != null)
							{
								string fullUrl = GetFullUrl(resolvedTargetUrlBuilder, val);
								if (!navigationNodes.ContainsKey(fullUrl))
								{
									navigationNodes[fullUrl] = new TaxonomyNavTreeNodeList();
								}
								if (!navigationNodes[fullUrl].Nodes.Contains(value))
								{
									navigationNodes[fullUrl].Nodes.Add(value);
								}
							}
							else
							{
								ULS.SendTraceTag(1585742u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "NavigationNodesLookUp::Initialize() : This is a weird case where the node is TermDriven but there is no TargetUrl. Node Id = '{0}' ", value.Id);
							}
						}
					}
					ULS.SendTraceTag(1585743u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "NavigationNodesLookUp::Initialize() : Obtained '{0}' nodes for web id = '{1}', termset id = '{2}'", num, navigationWeb.WebId, navigationWeb.TermSetId);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		private static string GetFullUrl(HttpUrlBuilder urlFromNav, SPSite site)
		{
			urlFromNav.Query.Pairs.Clear();
			string text = urlFromNav.ToString();
			return site.MakeFullUrl(text).ToUpper(CultureInfo.InvariantCulture);
		}

		public void Update(string url)
		{
			if (!navigationNodes.ContainsKey(url))
			{
				return;
			}
			TaxonomyNavTreeNodeList taxonomyNavTreeNodeList = navigationNodes[url];
			using (TaxonomyNavigation.BeginReaderElevationForTermStores(navigationSite.Session))
			{
				foreach (NavigationTerm node in taxonomyNavTreeNodeList.Nodes)
				{
					Term taxonomyTerm = node.GetTaxonomyTerm(navigationSite.Session);
					try
					{
						bool shouldRevert = false;
						taxonomyTerm.TermStore.RunWithElevation(ref shouldRevert);
						try
						{
							taxonomyTerm.SetLocalCustomProperty("_Sys_ChangeTime", DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
						}
						finally
						{
							if (shouldRevert)
							{
								taxonomyTerm.TermStore.RevertElevation();
							}
						}
					}
					catch (UnauthorizedAccessException)
					{
						string text = "null";
						if (navigationSite.SiteForSession != null && navigationSite.SiteForSession.RootWeb.CurrentUser != null)
						{
							text = ((SPPrincipal)navigationSite.SiteForSession.RootWeb.CurrentUser).Name;
						}
						ULS.SendTraceWithCallStackTag(1709772u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "NavigationNodesLookup::Update : Failed with unauthorized access exception. Url = '{0}', SPSite Url = '{1}', Current User = '{2}'", url, navigationSite.SiteUrl, text);
						throw;
					}
					navigationTermStores[taxonomyTerm.TermStore] = true;
				}
			}
		}

		public void CommitChanges()
		{
			foreach (TermStore key in navigationTermStores.Keys)
			{
				key.CommitAll();
			}
		}
	}

	internal class SearchChangeLog
	{
		internal static class SQLDateTimeWrapper
		{
			public static DateTime MinValue => new DateTime(1899, 12, 30, 0, 0, 0, DateTimeKind.Utc);

			public static DateTime MaxValue => new DateTime(2079, 6, 6, 23, 59, 0, DateTimeKind.Utc);

			public static bool IsMinDate(DateTime date)
			{
				return MinValue.Year == date.Year;
			}

			public static bool IsInValidRange(DateTime date)
			{
				int year = date.Year;
				if (MinValue.Year < year)
				{
					return MaxValue.Year > year;
				}
				return false;
			}
		}

		internal const int MaxSearchRows = 1000;

		internal const int CrawlErrorId = 0;

		internal const int CrawlErrorLevel = 0;

		internal static string[] ExcludedFolders = new string[3] { "/SitePages/", "/Lists/", "/Forms/" };

		private SPContentDatabase contentDatabase;

		private SPWebApplication webApplication;

		private static bool crawlLogPermsEnsured = false;

		private static readonly object lockObject = new object();

		private static readonly TimeSpan absoluteMaxTimeBeforeReset = new TimeSpan(5, 0, 0, 0);

		private SearchServiceApplicationProxy ssaProxy;

		private DateTime savedSearchCrawlTime = SQLDateTimeWrapper.MinValue;

		internal SearchServiceApplicationProxy SSAProxy
		{
			get
			{
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0049: Expected O, but got Unknown
				//IL_005d: Unknown result type (might be due to invalid IL or missing references)
				if ((SPPersistedObject)(object)ssaProxy == (SPPersistedObject)null)
				{
					SPServiceApplicationProxyGroup val = webApplication.ServiceApplicationProxyGroup;
					if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
					{
						val = SPServiceApplicationProxyGroup.Default;
					}
					SPServiceContext context = SPServiceContext.GetContext(val, SPSiteSubscriptionIdentifier.Default);
					ssaProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(context);
					if ((SPPersistedObject)(object)ssaProxy == (SPPersistedObject)null || (int)((SPPersistedObject)ssaProxy).Status != 0)
					{
						ULS.SendTraceTag(2376850u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Unable to get the default Search service application proxy or the proxy is offline. Timer job run for webapp {0} failed at this time.", ((SPPersistedObject)webApplication).DisplayName);
						throw new ArgumentException();
					}
				}
				return ssaProxy;
			}
		}

		public SearchChangeLog(SPContentDatabase db, SPWebApplication webApp)
		{
			CommonUtilities.ConfirmNotNull(db, "db");
			CommonUtilities.ConfirmNotNull(webApp, "webApp");
			contentDatabase = db;
			webApplication = webApp;
		}

		private static DateTime Min(DateTime time1, DateTime time2)
		{
			if (!(time1 < time2))
			{
				return time2;
			}
			return time1;
		}

		private static bool ShouldProcessUrl(string fullUrl)
		{
			if (string.IsNullOrWhiteSpace(fullUrl))
			{
				return false;
			}
			if (!fullUrl.Trim('/').EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			string[] excludedFolders = ExcludedFolders;
			foreach (string value in excludedFolders)
			{
				if (fullUrl.IndexOf(value, StringComparison.OrdinalIgnoreCase) > 0)
				{
					return false;
				}
			}
			return true;
		}

		internal List<RecentlyCrawledSiteInfo> GetChanges(DateTime currentSnapShotTime)
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Expected O, but got Unknown
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Expected O, but got Unknown
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Expected O, but got Unknown
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Expected O, but got Unknown
			Dictionary<Guid, RecentlyCrawledSiteInfo> dictionary = new Dictionary<Guid, RecentlyCrawledSiteInfo>();
			SearchServiceApplicationProxy sSAProxy = SSAProxy;
			EnsureCrawlLogPerms(sSAProxy);
			Initialize(currentSnapShotTime);
			string empty = string.Empty;
			DateTime dateTime = savedSearchCrawlTime;
			DateTime dateTime2 = dateTime;
			TimeSpan timeSpan = currentSnapShotTime.Subtract(dateTime);
			if (timeSpan > absoluteMaxTimeBeforeReset)
			{
				ULS.SendTraceTag(2478166u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "Timer job has not run in 5 days. Changes can only be picked up using a full crawl for web application {0}.", ((SPPersistedObject)webApplication).DisplayName);
				return null;
			}
			try
			{
				DataTable dataTable = null;
				foreach (int sharePointContentSource in sSAProxy.GetSharePointContentSources())
				{
					dateTime2 = (dateTime = savedSearchCrawlTime);
					while (dateTime2 < currentSnapShotTime)
					{
						dateTime = dateTime2;
						dateTime2 = Min(dateTime2.AddMinutes(6.0), currentSnapShotTime);
						SPMonitoredScope val = new SPMonitoredScope("GetCrawledUrls", 5000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(1) });
						try
						{
							dataTable = sSAProxy.GetCrawledUrls((Guid?)null, false, 2147483647L, empty, false, sharePointContentSource, 0, 0, dateTime, dateTime2);
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
						if (dataTable == null || dataTable.Rows == null || dataTable.Rows.Count <= 0)
						{
							ULS.SendTraceTag(2376851u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetChanges :: Search service application proxy '{0}' did not get any changes for Web Application {1}", ((SPPersistedObject)sSAProxy).Name, ((SPPersistedObject)webApplication).Id.ToString());
							continue;
						}
						ULS.SendTraceTag(2376852u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetChanges :: Search service application '{0}' Web Application ID '{1}' contains '{2}' recently crawled URLs.", ((SPPersistedObject)sSAProxy).Name, ((SPPersistedObject)webApplication).Id, dataTable.Rows.Count);
						SPMonitoredScope val2 = new SPMonitoredScope("GetSiteInfoForCrawledUrls", 10000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(1) });
						try
						{
							foreach (DataRow row in dataTable.Rows)
							{
								DateTime dateTime3 = SQLDateTimeWrapper.MinValue;
								string text = string.Empty;
								try
								{
									text = (row[Strings.FullUrl] as string).ToUpperInvariant();
									dateTime3 = SetDateTimeKindAsUTC((DateTime)row[Strings.TimeStamp]);
									if (!ShouldProcessUrl(text))
									{
										ULS.SendTraceTag(2889683u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetChanges :: Url = '{0}' was skipped. TimeStamp = '{1}'", text, dateTime3);
									}
									else
									{
										UpdateRecentlyCrawledUrlInfo(row, dictionary);
										ULS.SendTraceTag(1585747u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetChanges :: Url = '{0}' TimeStamp = '{1}'", text, dateTime3);
									}
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(1585748u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetChanges :: Unable to process a row in the crawled urls returned by CrawlLog. Url = '{0}' TimeStamp = '{1}'. Exception : {2}", text, dateTime3, ex.ToString());
								}
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1585750u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetChanges :: Unable to get  GetCrawledUrls for webapp db id = {0}, query string = {1}, start time = {2} (UTC), end time = {3} (UTC). Exception : {4}", ((SPPersistedObject)webApplication).Id, empty, dateTime, currentSnapShotTime, ex2.ToString());
			}
			return dictionary.Values.ToList();
		}

		private static void UpdateRecentlyCrawledUrlInfo(DataRow row, Dictionary<Guid, RecentlyCrawledSiteInfo> crawlInfo)
		{
			if (row == null || crawlInfo == null)
			{
				return;
			}
			string text = (row[Strings.FullUrl] as string).ToUpperInvariant();
			DateTime value = SetDateTimeKindAsUTC((DateTime)row[Strings.TimeStamp]);
			if (!Uri.TryCreate(text, UriKind.Absolute, out var result))
			{
				ULS.SendTraceTag(2376853u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLog :: Skipping url {0}: Not a valid Uri", text);
				return;
			}
			if (result.Scheme != Uri.UriSchemeHttp && result.Scheme != Uri.UriSchemeHttps)
			{
				ULS.SendTraceTag(2376854u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLog :: Skipping url {0}: Protocol not supported", text);
				return;
			}
			RecentlyCrawledSiteInfo recentlyCrawledSiteInfo = GetCrawledSiteInfo(text);
			if (recentlyCrawledSiteInfo == null)
			{
				ULS.SendTraceTag(2376855u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLog :: Could not get site information for url:{0}. This may not be a sharepoint content source or site may have been deleted", text);
			}
			else if (crawlInfo.ContainsKey(recentlyCrawledSiteInfo.SiteId))
			{
				recentlyCrawledSiteInfo = crawlInfo[recentlyCrawledSiteInfo.SiteId];
			}
			else
			{
				crawlInfo.Add(recentlyCrawledSiteInfo.SiteId, recentlyCrawledSiteInfo);
			}
			if (recentlyCrawledSiteInfo != null)
			{
				if (recentlyCrawledSiteInfo.RecentlyCrawledUrls == null)
				{
					recentlyCrawledSiteInfo.RecentlyCrawledUrls = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
				}
				if (!recentlyCrawledSiteInfo.RecentlyCrawledUrls.ContainsKey(text))
				{
					recentlyCrawledSiteInfo.RecentlyCrawledUrls.Add(text, value);
				}
				ULS.SendTraceTag(2376856u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLog :: Got site information for url:{0}. SiteUrl: {1}, SiteID: {2}.", text, recentlyCrawledSiteInfo.SiteUrl, recentlyCrawledSiteInfo.SiteId);
			}
		}

		private static RecentlyCrawledSiteInfo GetCrawledSiteInfo(string fullUrl)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			RecentlyCrawledSiteInfo recentlyCrawledSiteInfo = new RecentlyCrawledSiteInfo();
			try
			{
				SPSite val = new SPSite(fullUrl);
				try
				{
					recentlyCrawledSiteInfo.SiteId = val.ID;
					recentlyCrawledSiteInfo.SiteUrl = val.Url;
					recentlyCrawledSiteInfo.ContentDatabaseId = ((SPPersistedObject)val.ContentDatabase).Id;
					recentlyCrawledSiteInfo.SiteSubscriptionId = SPServiceApplicationUtilities.DefaultPartitionId;
					if (val.SiteSubscription != null)
					{
						recentlyCrawledSiteInfo.SiteSubscriptionId = SPSiteSubscriptionIdentifier.op_Implicit(val.SiteSubscription.Id);
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(2376857u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SearchChangeLog :: Skipping url {0}: A valid SharePoint Site object could not be found. {1}", fullUrl, ex.ToString());
				recentlyCrawledSiteInfo = null;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2376858u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SearchChangeLog :: Skipping url {0}: Unknown exception when trying to get SharePoint Site object. {1}", fullUrl, ex2.ToString());
				recentlyCrawledSiteInfo = null;
			}
			return recentlyCrawledSiteInfo;
		}

		private void Initialize(DateTime currentSnapShotTime)
		{
			savedSearchCrawlTime = contentDatabase.LastSearchCrawlSyncTime;
			if (savedSearchCrawlTime == DateTime.MinValue)
			{
				DateTime dateTime = currentSnapShotTime.Subtract(new TimeSpan(0, 0, 6, 0));
				ULS.SendTraceTag(2376859u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Timer job has never run before for farm with central admin db {0}. Initializing a start time. Any changes prior to {1} (UTC) will not be crawled incrementally", ((SPPersistedObject)contentDatabase).Name, dateTime);
				savedSearchCrawlTime = dateTime;
			}
		}

		internal static void SetLastChangeDetectionTime(SPContentDatabase centralAdminDB, DateTime currentSnapShotTime)
		{
			centralAdminDB.LastSearchCrawlSyncTime = SetDateTimeKindAsUTC(currentSnapShotTime);
			ULS.SendTraceTag(1585757u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "setSavedSearchCrawlTime: Saving the new search crawl time = '{0}'", currentSnapShotTime);
		}

		private static void EnsureCrawlLogPerms(SearchServiceApplicationProxy searchAppProxy)
		{
			if (crawlLogPermsEnsured)
			{
				return;
			}
			lock (lockObject)
			{
				if (!crawlLogPermsEnsured)
				{
					List<string> list = new List<string>();
					list.Add(((SPWindowsService)SPFarm.Local.TimerService).ProcessIdentity.Username);
					List<string> list2 = new List<string>();
					searchAppProxy.UpdateCrawlLogPrincipal(Guid.Empty, list, list2);
					crawlLogPermsEnsured = true;
				}
			}
		}

		private static DateTime SetDateTimeKindAsUTC(DateTime dateTime)
		{
			DateTime result = dateTime;
			if (dateTime.Kind == DateTimeKind.Unspecified)
			{
				result = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
			}
			else if (dateTime.Kind == DateTimeKind.Local)
			{
				ULS.SendTraceTag(1585762u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "SetDateTimeKindAsUTC :  = Trying to set the UTC DateTimeKind for a Local DateTime'{0}'", dateTime);
			}
			return result;
		}
	}

	public const string JobName = "SearchChangeLogGeneratorJobDefinition";

	public override string DisplayName => Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("SearchChangeLogGeneratorTimerJobTitle");

	public override string Description => Microsoft.SharePoint.Publishing.Internal.Resources.GetString("SearchChangeLogGeneratorTimerJobDescription");

	private static SPContentDatabase AdministrationWebApplicationContentDB
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			SPContentDatabase val = null;
			SPWebServiceCollection val2 = new SPWebServiceCollection(SPFarm.Local);
			foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val2)
			{
				foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
				{
					if (item2.IsAdministrationWebApplication)
					{
						if (item2.ContentDatabases != null && ((SPBaseCollection)item2.ContentDatabases).Count > 0 && SPContentDatabaseJobDefinition.CanProcessContentDatabase(val = item2.ContentDatabases[0]))
						{
							return val;
						}
						ULS.SendTraceWithCallStackTag(2478168u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "SearchChangeLogGeneratorJobDefinition.Execute(): There was no valid database to get last changed time in admin web application {0}.", ((SPPersistedObject)item2).DisplayName);
						return null;
					}
				}
			}
			return null;
		}
	}

	public override bool EnableBackup => true;

	public SearchChangeLogGeneratorJobDefinition()
	{
	}

	public SearchChangeLogGeneratorJobDefinition(SPService service, SPServer server, SPJobLockType lockType)
		: base("SearchChangeLogGeneratorJobDefinition", service, server, lockType)
	{
	}//IL_0008: Unknown result type (might be due to invalid IL or missing references)


	public override void Update()
	{
		ULS.SendTraceWithCallStackTag(1585794u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLogGeneratorJobDefinition.Update(): Begin. JobDefName: '{0}'.", ((SPPersistedObject)this).Name);
		((SPJobDefinition)this).Update();
		ULS.SendTraceTag(1585795u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLogGeneratorJobDefinition.Update(): End. JobDefName: '{0}'.", ((SPPersistedObject)this).Name);
	}

	public override void Execute(Guid targetInstanceId)
	{
		Run();
	}

	private void Run()
	{
		//IL_02de: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		ULS.SendTraceWithCallStackTag(1585796u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLogGeneratorJobDefinition.Execute(): Begin. JobDefName: '{0}'.", ((SPPersistedObject)this).Name);
		try
		{
			SPContentDatabase administrationWebApplicationContentDB = AdministrationWebApplicationContentDB;
			if ((SPPersistedObject)(object)administrationWebApplicationContentDB == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(2478167u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "SearchChangeLogGeneratorJobDefinition.Execute(): The administration database is not available to generate time stamps.");
				return;
			}
			DateTime utcNow = DateTime.UtcNow;
			List<RecentlyCrawledSiteInfo> list = new List<RecentlyCrawledSiteInfo>();
			List<Guid> list2 = new List<Guid>();
			SPWebServiceCollection val = new SPWebServiceCollection(SPFarm.Local);
			foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)(object)val)
			{
				foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
				{
					if ((SPPersistedObject)(object)item2 == (SPPersistedObject)null)
					{
						ULS.SendTraceWithCallStackTag(1585797u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "SearchChangeLogGeneratorJobDefinition.Execute(): Failed retrieving current WebAplication. Aborting change log generation: '{0}'.", ((SPPersistedObject)this).Name);
						continue;
					}
					if (item2.IsAdministrationWebApplication)
					{
						ULS.SendTraceTag(2376860u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SearchChangeLogGeneratorJobDefinition.Execute(): Skipping central admin web application.");
						continue;
					}
					SearchChangeLog searchChangeLog = new SearchChangeLog(administrationWebApplicationContentDB, item2);
					if (!list2.Contains(((SPPersistedObject)searchChangeLog.SSAProxy).Id))
					{
						List<RecentlyCrawledSiteInfo> changes = searchChangeLog.GetChanges(utcNow);
						if (changes != null)
						{
							list.AddRange(changes);
						}
						list2.Add(((SPPersistedObject)searchChangeLog.SSAProxy).Id);
					}
				}
			}
			if (list != null && list.Count > 0)
			{
				NavigationEnabledSites navigationEnabledSites = null;
				try
				{
					navigationEnabledSites = new NavigationEnabledSites(list);
					foreach (KeyValuePair<Guid, NavigationEnabledSite> site in navigationEnabledSites.Sites)
					{
						Guid siteId = site.Key;
						RecentlyCrawledSiteInfo recentlyCrawledSiteInfo = list.Find((RecentlyCrawledSiteInfo siteInfo) => siteInfo.SiteId == siteId);
						if (recentlyCrawledSiteInfo == null || recentlyCrawledSiteInfo.RecentlyCrawledUrls == null)
						{
							ULS.SendTraceTag(2376861u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Skipping site {0}. No crawled urls", (recentlyCrawledSiteInfo == null) ? "null" : recentlyCrawledSiteInfo.SiteUrl);
							continue;
						}
						Dictionary<string, DateTime> recentlyCrawledUrls = recentlyCrawledSiteInfo.RecentlyCrawledUrls;
						NavigationEnabledSite value = site.Value;
						try
						{
							if (recentlyCrawledUrls.Count > 0 && recentlyCrawledUrls.Count < 1000)
							{
								NavigationNodesLookUp navigationNodesLookUp = new NavigationNodesLookUp(value);
								foreach (string key in recentlyCrawledUrls.Keys)
								{
									navigationNodesLookUp.Update(key);
								}
								navigationNodesLookUp.CommitChanges();
							}
							if (recentlyCrawledUrls.Count >= 1000)
							{
								value.UpdateAll();
							}
						}
						catch (FileNotFoundException ex)
						{
							ULS.SendTraceTag(1709637u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SearchChangeLogGeneratorJobDefinition.Execute(): Exception occured while getting changes for site: (FileNotFoundException) Exception '{0}'", ex.ToString());
						}
						catch (SPException ex2)
						{
							SPException ex3 = ex2;
							ULS.SendTraceTag(1709638u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SearchChangeLogGeneratorJobDefinition.Execute(): Exception occured while getting changes for site: (SP) Exception '{0}'", ((object)ex3).ToString());
						}
					}
				}
				finally
				{
					if (navigationEnabledSites != null)
					{
						navigationEnabledSites.Dispose();
						navigationEnabledSites = null;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(2376862u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "No changes were detected at this time {0}", utcNow);
			}
			SearchChangeLog.SetLastChangeDetectionTime(administrationWebApplicationContentDB, utcNow);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(1585798u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "SearchChangeLogGeneratorJobDefinition.Execute(): Exception occured while generating search change logs: '{0}'", ex4.Message);
		}
		ULS.SendTraceWithCallStackTag(1585799u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLogGeneratorJobDefinition.Execute(): End. JobDefName: '{0}'.", ((SPPersistedObject)this).Name);
	}

	public override bool OnAbort(object sender, SPBackupRestoreInformation info)
	{
		ULS.SendTraceWithCallStackTag(1585800u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLogGeneratorJobDefinition.OnAbort(): Begin. JobDefName: '{0}'.", ((SPPersistedObject)this).Name);
		ULS.SendTraceWithCallStackTag(1585801u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLogGeneratorJobDefinition.OnAbort(): End. JobDefName: '{0}'.", ((SPPersistedObject)this).Name);
		return ((SPJobDefinition)this).OnAbort(sender, info);
	}

	public override bool OnBackup(object sender, SPBackupInformation info)
	{
		ULS.SendTraceWithCallStackTag(1585802u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLogGeneratorJobDefinition.OnBackup(): Begin. JobDefName: '{0}'.", ((SPPersistedObject)this).Name);
		ULS.SendTraceWithCallStackTag(1585803u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLogGeneratorJobDefinition.OnBackup(): End. JobDefName: '{0}'.", ((SPPersistedObject)this).Name);
		return ((SPJobDefinition)this).OnBackup(sender, info);
	}

	public override bool OnRestore(object sender, SPRestoreInformation info)
	{
		ULS.SendTraceWithCallStackTag(1585804u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLogGeneratorJobDefinition.OnRestore(): Begin. JobDefName: '{0}'.", ((SPPersistedObject)this).Name);
		ULS.SendTraceWithCallStackTag(1585805u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SearchChangeLogGeneratorJobDefinition.OnRestore(): End. JobDefName: '{0}'.", ((SPPersistedObject)this).Name);
		return ((SPJobDefinition)this).OnRestore(sender, info);
	}
}
