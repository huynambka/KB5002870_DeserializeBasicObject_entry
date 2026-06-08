using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebServices;

internal static class FriendlyUrlCrawlerService
{
	internal enum MonitoredScopeThresholds : uint
	{
		GetChangedWebsFromTaxonomy = 30000u,
		GetTaxonomyWebsFromContentDatabase = 50000u,
		GetAllFriendlyUrls = 50000u,
		GetChangedWebsFromSharePoint = 30000u,
		GetSecurityChangesFromSharePoint = 30000u
	}

	private const int PageSize = 500;

	private const string TopicPagesUniqueIdForSearch = "4255e18a-560d-4e26-8550-cea5a2849366";

	private static Guid friendlyUrlsFeatureId = FeatureIds.OfficePublishingWeb;

	internal static ContentSlice[] GetAllContentSlices()
	{
		ULS.SendTraceTag(901131u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetAllContentSlices: Entering.");
		Validate();
		ContentSlice[] allContentSlicesCore;
		try
		{
			allContentSlicesCore = GetAllContentSlicesCore();
		}
		catch (Exception ex)
		{
			throw PublishingSoapException.MakeSoapException(ex);
		}
		ULS.SendTraceTag(901132u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetAllContentSlices: Leaving.... Count of DBs returned = '{0}'", allContentSlicesCore.Length);
		return allContentSlicesCore;
	}

	internal static FriendlyUrlBasedWeb[] GetFriendlyUrlBasedWebs(Guid contentPartitionId, ref string pagingToken)
	{
		ULS.SendTraceTag(901139u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetFriendlyUrlBasedWebs: Entering.");
		Validate();
		List<FriendlyUrlBasedWeb> list = null;
		FriendlyUrlBasedWeb[] result = null;
		try
		{
			list = GetAllWebsCore(contentPartitionId, ref pagingToken);
			if (list != null)
			{
				result = list.ToArray();
			}
		}
		catch (Exception ex)
		{
			throw PublishingSoapException.MakeSoapException(ex);
		}
		ULS.SendTraceTag(901140u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetFriendlyUrlBasedWebs: Leaving.");
		return result;
	}

	internal static FriendlyUrlBasedWeb[] GetChangedFriendlyUrlBasedWebs(Guid contentPartitionId, string changeToken, ref string pagingToken)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PublishingService-GetChangedFriendlyUrlBasedWebs", TaggingUtilities.ReserveTag(6108945u), TaggingUtilities.ReserveTag(6108946u), TaggingUtilities.ReserveTag(6108947u), (SPLogType)0);
		ULS.SendTraceTag(901141u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetChangedFriendlyUrlBasedWebs: Entering.");
		try
		{
			Validate();
		}
		catch (ThreadAbortException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6148951u), ex);
			throw;
		}
		List<FriendlyUrlBasedWeb> list = null;
		FriendlyUrlBasedWeb[] result = null;
		try
		{
			ChangeToken changeToken2 = ChangeToken.Deserialize(changeToken);
			if (changeToken2 == null)
			{
				ULS.SendTraceTag(901142u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingService.GetChangedFriendlyUrlBasedWebs: Called with an empty token. This will not return changed webs but it will return all webs.");
				list = GetAllWebsCore(contentPartitionId, ref pagingToken);
			}
			else
			{
				list = GetChangedWebsCore(contentPartitionId, changeToken2, ref pagingToken);
			}
			if (list != null)
			{
				result = list.ToArray();
			}
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6108948u), ex2);
			throw PublishingSoapException.MakeSoapException(ex2);
		}
		finally
		{
			if (list != null)
			{
				list.Clear();
				list = null;
			}
		}
		ULS.SendTraceTag(901143u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetChangedFriendlyUrlBasedWebs: Leaving.");
		sPReliabilityMonitor.Success();
		return result;
	}

	internal static FriendlyUrl[] GetAllFriendlyUrls(Guid siteId, Guid webId, ref string pagingToken)
	{
		ULS.SendTraceTag(901148u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetAllFriendlyUrls: Entering.");
		List<FriendlyUrl> list = null;
		FriendlyUrl[] result = null;
		Validate();
		try
		{
			list = GetAllFriendlyUrlsCore(siteId, webId, ref pagingToken);
			if (list != null)
			{
				result = list.ToArray();
			}
		}
		catch (Exception ex)
		{
			throw PublishingSoapException.MakeSoapException(ex);
		}
		ULS.SendTraceTag(901149u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetAllFriendlyUrls: Leaving...");
		return result;
	}

	internal static FriendlyUrl[] GetChangedFriendlyUrls(Guid siteId, Guid webId, ref string pagingToken)
	{
		ULS.SendTraceTag(901153u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetAllFriendlyUrls: Entering.");
		List<FriendlyUrl> list = null;
		FriendlyUrl[] result = null;
		Validate();
		try
		{
			list = GetChangedFriendlyUrlsImpl(siteId, webId, ref pagingToken);
			if (list != null)
			{
				result = list.ToArray();
			}
		}
		catch (Exception ex)
		{
			throw PublishingSoapException.MakeSoapException(ex);
		}
		ULS.SendTraceTag(901154u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetAllFriendlyUrls: Leaving...");
		return result;
	}

	internal static FriendlyUrl GetFriendlyUrl(string url)
	{
		ULS.SendTraceTag(901185u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetFriendlyUrlProperties: Entering.");
		FriendlyUrl friendlyUrl = null;
		Validate();
		PublishingSoapException.ThrowSoapExceptionIfNullorEmpty(url, "friendlyUrl");
		try
		{
			friendlyUrl = GetFriendlyUrlCore(url);
		}
		catch (Exception ex)
		{
			throw PublishingSoapException.MakeSoapException(ex);
		}
		ULS.SendTraceTag(901186u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetFriendlyUrlProperties: Leaving...");
		return friendlyUrl;
	}

	private static ContentSlice[] GetAllContentSlicesCore()
	{
		List<ContentSlice> list = new List<ContentSlice>();
		int num = 0;
		Uri currentUri = CommonUtilities.CurrentUri;
		ValidateAuthorization();
		SPWebApplication val = SPWebApplication.Lookup(currentUri);
		num = ((SPBaseCollection)val.ContentDatabases).Count;
		if (num > 0)
		{
			DateTime dateTime = DateTime.Now.ToUniversalTime();
			int num2 = 0;
			foreach (SPContentDatabase contentDatabase in val.ContentDatabases)
			{
				int currentSiteCount = contentDatabase.CurrentSiteCount;
				if (currentSiteCount > 0)
				{
					ContentSlice contentSlice = new ContentSlice();
					contentSlice.Id = ((SPPersistedObject)contentDatabase).Id;
					ChangeToken changeToken = new ChangeToken();
					changeToken.ContentPartitionChangeToken = ((object)contentDatabase.CurrentChangeToken).ToString();
					changeToken.TimeAdded = dateTime;
					contentSlice.ChangeToken = changeToken.Serialize();
					list.Add(contentSlice);
					ULS.SendTraceTag(1396939u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "PublishingService.GetAllContentSlicesCore: Found content db {0} with change token '{1}', TimeAdded {2}", contentSlice.Id, contentSlice.ChangeToken, dateTime);
				}
				else
				{
					ULS.SendTraceTag(1396940u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetAllContentSlicesCore: Not returning db {0} since it has '{1}' sites", ((SPPersistedObject)contentDatabase).Id, currentSiteCount);
				}
				num2 = checked(num2 + 1);
			}
		}
		return list.ToArray();
	}

	private static List<FriendlyUrlBasedWeb> GetAllWebsCore(Guid contentDatabaseId, ref string pagingToken)
	{
		ULS.SendTraceTag(901134u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetAllWebsCore: contentDatabaseId = '{0}', PagingToken = '{1}'", contentDatabaseId, string.IsNullOrEmpty(pagingToken) ? "(null)" : pagingToken);
		List<FriendlyUrlBasedWeb> list = new List<FriendlyUrlBasedWeb>();
		List<IPageable> list2 = null;
		SPContentDatabase val = null;
		ValidateAuthorization();
		SPWebApplication val2 = SPWebApplication.Lookup(CommonUtilities.CurrentUri);
		val = val2.ContentDatabases[contentDatabaseId];
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			list2 = GetTaxonomyWebsFromContentDatabase(val, pagingToken);
			ULS.SendTraceTag(901135u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetAllWebsCore: Number of webs found with  the feature '{0}' enabled = '{1}'", friendlyUrlsFeatureId, list2?.Count ?? 0);
			if (list2 != null && list2.Count != 0)
			{
				PagedObjects<IPageable> pagedObjects = new PagedObjects<IPageable>(list2, 500);
				long lastPageId = DeserializePagingToken(pagingToken);
				ULS.SendTraceTag(901136u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetAllWebsCore: Paging Token '{0}'", lastPageId);
				list2 = pagedObjects.GetNextPage(ref lastPageId);
				if (list2 != null && list2.Count != 0)
				{
					foreach (IPageable item in list2)
					{
						if (item is ContentWebWrapper contentWebWrapper)
						{
							list.Add(contentWebWrapper.Web);
						}
					}
				}
				pagingToken = SerializePagingToken(lastPageId);
			}
			else
			{
				ULS.SendTraceTag(901137u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingService.GetAllWebs: No webs found with  the feature '{0}' enabled", friendlyUrlsFeatureId);
			}
		}
		else
		{
			ULS.SendTraceTag(901138u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingService.GetAllWebs: Unable to find content db with id = '{0}'", contentDatabaseId);
		}
		return list;
	}

	private static List<FriendlyUrlBasedWeb> GetChangedWebsCore(Guid contentDatabaseId, ChangeToken changeToken, ref string pagingToken)
	{
		List<FriendlyUrlBasedWeb> list = new List<FriendlyUrlBasedWeb>();
		List<IPageable> list2 = null;
		SPContentDatabase val = null;
		ValidateAuthorization();
		SPWebApplication val2 = SPWebApplication.Lookup(CommonUtilities.CurrentUri);
		val = val2.ContentDatabases[contentDatabaseId];
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			ChangedWebsCalculator changedWebsCalculator = new ChangedWebsCalculator(val, changeToken);
			list2 = changedWebsCalculator.GetChangedWebs();
			ULS.SendTraceTag(901144u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetChangedWebsCore: Number of changed webs found = '{0}'", list2?.Count ?? 0);
			if (list2 != null && list2.Count != 0)
			{
				PagedObjects<IPageable> pagedObjects = new PagedObjects<IPageable>(list2, 500);
				long lastPageId = DeserializePagingToken(pagingToken);
				ULS.SendTraceTag(901145u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetChangedWebsCore: Paging Token '{0}'", lastPageId);
				list2 = pagedObjects.GetNextPage(ref lastPageId);
				if (list2 != null && list2.Count != 0)
				{
					foreach (IPageable item in list2)
					{
						if (item is ContentWebWrapper contentWebWrapper)
						{
							list.Add(contentWebWrapper.Web);
						}
					}
				}
				pagingToken = SerializePagingToken(lastPageId);
				if (list2 != null)
				{
					list2.Clear();
					list2 = null;
				}
			}
			else
			{
				ULS.SendTraceTag(901146u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingService.GetAllWebs: No webs found with  the feature '{0}' enabled", friendlyUrlsFeatureId);
			}
		}
		else
		{
			ULS.SendTraceTag(901147u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingService.GetAllWebs: Unable to find content db with id = '{0}'", contentDatabaseId);
		}
		return list;
	}

	private static List<FriendlyUrl> GetAllFriendlyUrlsCore(Guid siteId, Guid webId, ref string pagingToken)
	{
		ULS.SendTraceTag(901150u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetAllFriendlyUrlsCore: Entering. SiteId = '{0}' WebId = '{1}'", siteId, webId);
		List<FriendlyUrl> list = new List<FriendlyUrl>();
		List<IPageable> list2 = null;
		list2 = GetAllFriendlyUrls(siteId, webId);
		if (list2 != null && list2.Count != 0)
		{
			PagedObjects<IPageable> pagedObjects = new PagedObjects<IPageable>(list2, 500);
			long lastPageId = DeserializePagingToken(pagingToken);
			ULS.SendTraceTag(901151u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetAllFriendlyUrlsCore: Paging Token '{0}'", lastPageId);
			list2 = pagedObjects.GetNextPage(ref lastPageId);
			pagingToken = SerializePagingToken(lastPageId);
			if (list2 != null)
			{
				foreach (IPageable item in list2)
				{
					if (item is FriendlyUrlWrapper friendlyUrlWrapper)
					{
						list.Add(friendlyUrlWrapper.FriendlyUrlNode);
					}
				}
			}
		}
		ULS.SendTraceTag(901152u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetAllFriendlyUrlsCore: Leaving. Number of friendly urls returned = '{0}'", list?.Count ?? 0);
		return list;
	}

	private static List<FriendlyUrl> GetChangedFriendlyUrlsImpl(Guid siteId, Guid webId, ref string pagingToken)
	{
		ULS.SendTraceTag(901155u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetChangedFriendlyUrlsImpl: Entering. SiteId = '{0}' WebId = '{1}'", siteId, webId);
		List<FriendlyUrl> list = new List<FriendlyUrl>();
		List<IPageable> list2 = null;
		ChangedFriendlyUrlsCalculator changedFriendlyUrlsCalculator = new ChangedFriendlyUrlsCalculator(siteId, webId);
		list2 = changedFriendlyUrlsCalculator.GetChangedFriendlyUrls();
		if (list2 != null && list2.Count != 0)
		{
			PagedObjects<IPageable> pagedObjects = new PagedObjects<IPageable>(list2, 500);
			long lastPageId = DeserializePagingToken(pagingToken);
			list2 = pagedObjects.GetNextPage(ref lastPageId);
			pagingToken = SerializePagingToken(lastPageId);
			if (list2 != null)
			{
				foreach (IPageable item in list2)
				{
					if (item is FriendlyUrlWrapper friendlyUrlWrapper)
					{
						list.Add(friendlyUrlWrapper.FriendlyUrlNode);
					}
				}
			}
		}
		ULS.SendTraceTag(901184u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetChangedFriendlyUrlsImpl: Leaving. Number of friendly urls returned = '{0}'", list?.Count ?? 0);
		return list;
	}

	private static FriendlyUrl GetFriendlyUrlCore(string url)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		ULS.SendTraceTag(901187u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.GetFriendlyUrlImpl: friendlyUrlString = '{0}'", url);
		ValidateAuthorization();
		FriendlyUrl friendlyUrl = null;
		SearchUrlsCache urlsCache = null;
		if (!HttpUrlBuilder.TryCreate(url, out var builder))
		{
			ULS.SendTraceTag(901188u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingService.GetFriendlyUrlImpl: friendlyUrlString = '{0}' is invalid", url);
			return friendlyUrl;
		}
		SPSite val = new SPSite(url);
		try
		{
			try
			{
				urlsCache = new SearchUrlsCache();
				SPWeb val2 = val.OpenWeb();
				try
				{
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.FURLConnectorFixUnexperiment))
					{
						GetFriendlyUrlCore(val, val2, builder, ref friendlyUrl, ref urlsCache);
					}
					else
					{
						using (new CacheManagerUtils.PrivateContextSite(val, val2.ID, disposeSites: false, allowSPContext: true))
						{
							GetFriendlyUrlCore(val, val2, builder, ref friendlyUrl, ref urlsCache);
						}
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				urlsCache?.Dispose();
				string output = ((friendlyUrl == null) ? "PublishingService.GetFriendlyUrlImpl failed and returned null" : "PublishingService.GetFriendlyUrlImpl succeeded and returned non-null");
				ULS.SendTraceTag(7084178u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, output);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return friendlyUrl;
	}

	private static void GetFriendlyUrlCore(SPSite site, SPWeb web, HttpUrlBuilder requestUrlBuilder, ref FriendlyUrl friendlyUrl, ref SearchUrlsCache urlsCache)
	{
		ICacheManager manager = CacheManagerFactory.GetManager(site);
		TaxonomySession taxonomySession = new TaxonomySession(manager.ObjectFactory.SuperReaderSite);
		if (taxonomySession == null)
		{
			ULS.SendTraceTag(901189u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingService.GetFriendlyUrlImpl: Unable to obtain TaxonomySession.");
		}
		using (TaxonomyNavigation.BeginReaderElevationForTermStores(taxonomySession))
		{
			NavigationTerm friendlyUrlTerm = null;
			if (TaxonomyNavigation.TryParseFriendlyUrl(site, requestUrlBuilder, out friendlyUrlTerm, out var _) && friendlyUrlTerm != null)
			{
				friendlyUrl = new FriendlyUrl();
				TaxonomyNavNodeToFriendlyUrl(web, friendlyUrlTerm, taxonomySession, ref friendlyUrl, ref urlsCache);
			}
			else
			{
				ULS.SendTraceTag(901190u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingService.GetFriendlyUrlImpl: Unable to obtain NavigationTerm for '{0}'", requestUrlBuilder);
			}
		}
	}

	private static void Validate()
	{
		PublishingSoapException.ThrowSoapExceptionIfNull(HttpContext.Current, "HttpContext.Current");
		PublishingSoapException.ThrowSoapExceptionIfNull(HttpContext.Current.User, "HttpContext.Current.User");
		PublishingSoapException.ThrowSoapExceptionIfNull(HttpContext.Current.Request, "HttpContext.Current.Request");
		ValidateAuthorization();
	}

	private static void ValidateAuthorization()
	{
		SPWebApplication val = SPWebApplication.Lookup(SPAlternateUrl.ContextUri);
		if (!SPUtility.IsCurrentUserSiteAuditor(val, (SPUrlZone)0))
		{
			throw new UnauthorizedAccessException();
		}
	}

	private static List<IPageable> GetTaxonomyWebsFromContentDatabase(SPContentDatabase contentDatabase, string pageToken)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("TopicPagesConnector.GetTaxonomyWebsFromContentDatabase", 50000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			bool flag = false;
			List<IPageable> list = new List<IPageable>();
			long num = (string.IsNullOrEmpty(pageToken) ? 0 : DeserializePagingToken(pageToken));
			SPFeatureQueryResultCollection val2 = null;
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PublishingService-GetTaxonomyWebs-QueryFeatures", TaggingUtilities.ReserveTag(7455130u), TaggingUtilities.ReserveTag(7455131u), TaggingUtilities.ReserveTag(7455132u), (SPLogType)0))
			{
				val2 = contentDatabase.QueryFeatures(friendlyUrlsFeatureId, num / 500);
				sPReliabilityMonitor.Success();
			}
			if (val2 != null)
			{
				IEnumerator<SPFeature> enumerator = val2.GetEnumerator();
				using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("PublishingService-GetTaxonomyWebs-Loop", TaggingUtilities.ReserveTag(7455133u), TaggingUtilities.ReserveTag(7455134u), TaggingUtilities.ReserveTag(7455135u), (SPLogType)0);
				try
				{
					do
					{
						using (SPReliabilityMonitor sPReliabilityMonitor3 = new SPReliabilityMonitor("PublishingService-GetTaxonomyWebs-MoveNext", TaggingUtilities.ReserveTag(7455136u), TaggingUtilities.ReserveTag(7455137u), TaggingUtilities.ReserveTag(7455138u), (SPLogType)0))
						{
							try
							{
								flag = !enumerator.MoveNext();
								sPReliabilityMonitor3.Success();
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(901191u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingService.GetTaxonomyWebsFromContentDatabase: MoveNext on featureQueryResultCollection failed with exception : {0}", ex);
								sPReliabilityMonitor3.ExpectedFailure(TaggingUtilities.ReserveTag(7624543u), "MoveNext can throw due to various reasons");
								continue;
							}
						}
						SPFeature current = enumerator.Current;
						if (current == null)
						{
							flag = true;
							ULS.SendTraceTag(901192u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingService.GetTaxonomyWebsFromContentDatabase: Feature is null. Possibly end of enumerator reached.");
							continue;
						}
						object parent = current.Parent;
						SPWeb val3 = (SPWeb)((parent is SPWeb) ? parent : null);
						if (val3 != null)
						{
							ULS.SendTraceTag(901193u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "PublishingService.GetTaxonomyWebsFromContentDatabase: Obtained SPWeb for publishing feature");
							ContentWebWrapper contentWebWrapper = new ContentWebWrapper();
							contentWebWrapper.Web = new FriendlyUrlBasedWeb();
							contentWebWrapper.Web.WebId = val3.ID;
							contentWebWrapper.Web.SiteId = val3.Site.ID;
							contentWebWrapper.Web.ServerRelativeWebUrl = val3.ServerRelativeUrl;
							list.Add(contentWebWrapper);
						}
						else
						{
							ULS.SendTraceTag(901194u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingService.GetTaxonomyWebsFromContentDatabase: feature.Parent is not SPWeb for Feature Id = '{0}", current.DefinitionId);
						}
					}
					while (!flag);
				}
				catch (InvalidOperationException)
				{
					ULS.SendTraceTag(901195u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingService.GetTaxonomyWebsFromContentDatabase: IInvalidOperationException. The underlying collection may have been modified");
					sPReliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(7455139u), "The underlying collection may have been modified.");
					throw;
				}
				sPReliabilityMonitor2.Success();
			}
			return list;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static List<IPageable> GetAllFriendlyUrls(Guid siteId, Guid webId)
	{
		//IL_021d: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		List<IPageable> list = new List<IPageable>();
		SearchUrlsCache urlsCache = null;
		ULS.SendTraceTag(2396637u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService:GetAllFriendlyUrls Started for siteId {0}; webId {1}.", siteId, webId);
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("TopicPagesConnector.GetAllFriendlyUrls", 50000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				SPSite val2 = new SPSite(siteId);
				try
				{
					try
					{
						urlsCache = new SearchUrlsCache();
						SPWeb val3 = val2.OpenWeb(webId);
						try
						{
							ICacheManager manager = CacheManagerFactory.GetManager(val2);
							TaxonomySession taxonomySession = new TaxonomySession(manager.ObjectFactory.SuperReaderSite);
							if (taxonomySession == null)
							{
								ULS.SendTraceTag(901196u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingService.GetFriendlyUrlPropertiesImpl: Unable to obtain TaxonomySession.");
								throw new InvalidOperationException(Resources.GetString("TaxonomySessionisNull"));
							}
							using (TaxonomyNavigation.BeginReaderElevationForTermStores(taxonomySession))
							{
								int numRetries = 1;
								IDictionary<string, NavigationTerm> navigationTermsByFriendlyUrlWithRetry = GetNavigationTermsByFriendlyUrlWithRetry(val2, val3.ID, numRetries);
								if (navigationTermsByFriendlyUrlWithRetry != null && navigationTermsByFriendlyUrlWithRetry.Count > 0)
								{
									int num = 0;
									foreach (KeyValuePair<string, NavigationTerm> item in navigationTermsByFriendlyUrlWithRetry)
									{
										num = checked(num + 1);
										FriendlyUrlWrapper friendlyUrlWrapper = new FriendlyUrlWrapper();
										friendlyUrlWrapper.FriendlyUrlNode = new FriendlyUrl();
										FriendlyUrl friendlyUrl = friendlyUrlWrapper.FriendlyUrlNode;
										if (string.IsNullOrEmpty(item.Key))
										{
											ULS.SendTraceTag(901197u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetAllFriendlyUrls : FriendlUrl has no Url specified");
											continue;
										}
										friendlyUrlWrapper.TermInternalId = num;
										friendlyUrlWrapper.TermSetInternalId = 1;
										TaxonomyNavNodeToFriendlyUrl(val3, item.Value, taxonomySession, ref friendlyUrl, ref urlsCache);
										if (friendlyUrlWrapper != null && friendlyUrl != null && !string.IsNullOrEmpty(friendlyUrl.SearchUrl))
										{
											list.Add(friendlyUrlWrapper);
										}
									}
								}
								else
								{
									ULS.SendTraceTag(901198u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetAllFriendlyUrls : No taxonomyTreeNodes for web id = '{0}' site id = '{1}'.", webId, siteId);
								}
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						urlsCache?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(901199u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetAllFriendlyUrls :Web id = '{0}' Site id = '{1}'. Failed due to exception '{2}'", webId, siteId, ex2);
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(3536904u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetAllFriendlyUrls :Web id = '{0}' Site id = '{1}'. FileNotFoundException opening site or web: '{2}'", webId, siteId, ex3);
		}
		return list;
	}

	internal static IDictionary<string, NavigationTerm> GetNavigationTermsByFriendlyUrlWithRetry(SPSite site, Guid webId, int numRetries = 3, int retryIntervalInMs = 10000)
	{
		IDictionary<string, NavigationTerm> dictionary = null;
		int num = 0;
		checked
		{
			while (true)
			{
				try
				{
					CachedAreaLookupBase cachedAreaLookup = new CachedAreaLookupBase(site, webId);
					if (HttpContext.Current != null)
					{
						using (new CacheManagerUtils.PrivateContextSite(site, webId, disposeSites: true, allowSPContext: true))
						{
							try
							{
								dictionary = TaxonomyNavigation.GetNavigationTermsByFriendlyUrl(cachedAreaLookup, includeInheritedSettings: false, enableExclusions: true, errorsAsExceptions: true, errorIfPersistedData: true);
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1872732u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetNavigationTermsByFriendlyUrl has thrown exception : {0}", ex.ToString());
								throw;
							}
							ULS.SendTraceTag(1872733u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetNavigationTermsByFriendlyUrlWithRetry : Succeeded at try '{0}'", num);
						}
					}
					else
					{
						ULS.SendTraceTag(1872734u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetNavigationTermsByFriendlyUrl is called without HttpContext hence skip security trimming.");
						dictionary = TaxonomyNavigation.GetNavigationTermsByFriendlyUrl(cachedAreaLookup, includeInheritedSettings: false, enableExclusions: false, errorsAsExceptions: true, errorIfPersistedData: true);
					}
				}
				catch (Exception ex2)
				{
					if (num >= numRetries - 1)
					{
						ULS.SendTraceTag(1872736u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetNavigationTermsByFriendlyUrlWithRetry : Last retry failed. Exception : {0}.", ex2.ToString());
						throw;
					}
					Thread.Sleep(retryIntervalInMs);
					ULS.SendTraceTag(1872735u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetNavigationTermsByFriendlyUrlWithRetry : Retry Number {0} The following exception occurred : {1}.", num + 1, ex2.ToString());
					goto IL_0126;
				}
				break;
				IL_0126:
				num++;
			}
			ULS.SendTraceTag(1872737u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetNavigationTermsByFriendlyUrlWithRetry : Returning '{0}' Urls", dictionary?.Count ?? 0);
			return dictionary;
		}
	}

	private static void TaxonomyNavNodeToFriendlyUrl(SPWeb web, NavigationTerm navNode, TaxonomySession taxonomySession, ref FriendlyUrl friendlyUrl, ref SearchUrlsCache urlsCache)
	{
		Guid termStoreId = navNode.TermSet.TermStoreId;
		Guid id = navNode.TermSet.Id;
		Guid id2 = navNode.Id;
		try
		{
			TermSet termSetFromTaxonomy = NavigationHelpers.GetTermSetFromTaxonomy(taxonomySession, termStoreId, id);
			Term term = termSetFromTaxonomy.GetTerm(id2);
			if (term == null)
			{
				ULS.SendTraceTag(901200u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "TaxonomyNavNodeToFriendlyUrl : Failed to obtain term with id = {0}.", id2);
				throw new InvalidOperationException(Resources.GetString("TermForFriendlyUrlisNull"));
			}
			friendlyUrl.ServerRelativeUrl = CommonUtilities.ConcatUrls(web.ServerRelativeUrl, navNode.GetWebRelativeFriendlyUrl());
			friendlyUrl.HostName = new Uri(web.Url).Host;
			friendlyUrl.LastUpdated = term.LastModifiedDate;
			TaxonomyNavPropertyBagAccessor taxonomyNavPropertyBagAccessor = TaxonomyNavPropertyBagAccessor.Create(term);
			string text = taxonomyNavPropertyBagAccessor.GetString("_Sys_Seo_PropBrowserTitle");
			if (!string.IsNullOrEmpty(text))
			{
				friendlyUrl.SeoPropertyBrowserTitle = text;
				friendlyUrl.Name = text;
			}
			string text2 = taxonomyNavPropertyBagAccessor.GetString("_Sys_Seo_PropDescription");
			if (!string.IsNullOrEmpty(text2))
			{
				friendlyUrl.SeoPropertyDescription = text2;
			}
			string text3 = taxonomyNavPropertyBagAccessor.GetString("_Sys_Seo_PropKeywords");
			if (!string.IsNullOrEmpty(text3))
			{
				friendlyUrl.SeoPropertyKeywords = text3;
			}
			string text4 = taxonomyNavPropertyBagAccessor.GetString("_Sys_Seo_PropSitemapNoIndex");
			if (!string.IsNullOrEmpty(text4) && bool.TryParse(text4, out var _))
			{
				friendlyUrl.SeoPropertyInternetSearchEngineInclusion = text4;
			}
			friendlyUrl.LastModified = DateTime.UtcNow;
			friendlyUrl.UniqueId = GetUniqueIdForFriendlyUrl(web.ID);
			if (navNode.LinkType != NavigationLinkType.FriendlyUrl)
			{
				return;
			}
			bool flag = true;
			NavigationTermSetView view = navNode.View;
			if (!view.ExcludeTermsByPermissions)
			{
				ULS.SendTraceWithCallStackTag(1709334u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TaxonomyNavNodeToFriendlyUrl : searchView.ExcludeTermsByPermissions = false. TermId = {0}", id2);
				view = navNode.View.GetCopy();
				view.ExcludeTermsByPermissions = true;
				flag = view.IsVisibleInView(navNode);
			}
			if (flag)
			{
				try
				{
					HttpUrlBuilder resolvedTargetUrlBuilder = navNode.GetResolvedTargetUrlBuilder(HttpUrlQueryBuilder.FromStringWithNull(string.Empty), null);
					if (resolvedTargetUrlBuilder != null)
					{
						resolvedTargetUrlBuilder.Query.Pairs.Clear();
						string text5 = resolvedTargetUrlBuilder.ToString();
						if (!string.IsNullOrEmpty(text5))
						{
							string uniqueId = string.Empty;
							friendlyUrl.SearchUrl = urlsCache.GetSearchUrl(web, text5, ref uniqueId);
							OtherProperty otherProperty = new OtherProperty();
							otherProperty.Key = "UniqueId";
							otherProperty.Value = uniqueId;
							friendlyUrl.OtherProperties = new OtherProperty[1] { otherProperty };
							ULS.SendTraceTag(2470661u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TaxonomyNavNodeToFriendlyUrl friendlyUrl.SearchUrl is :  '{0}'", string.IsNullOrEmpty(friendlyUrl.SearchUrl) ? "empty" : friendlyUrl.SearchUrl);
						}
					}
					return;
				}
				catch (Exception ex)
				{
					friendlyUrl = null;
					ULS.SendTraceTag(1585806u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TaxonomyNavNodeToFriendlyUrl Exception '{0}' encountered", ex.ToString());
					return;
				}
			}
			ULS.SendTraceTag(1709335u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TaxonomyNavNodeToFriendlyUrl : setting friendlyUrl '{0}' to null since its excluded from the view.", friendlyUrl.ServerRelativeUrl);
			friendlyUrl = null;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(901201u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "GetFriendlyUrlsFromNav : Exception '{0}' encountered", ex2.ToString());
			throw;
		}
	}

	internal static string GetUniqueIdForFriendlyUrl(Guid webId)
	{
		string empty = string.Empty;
		Guid guid = Guid.Parse("4255e18a-560d-4e26-8550-cea5a2849366");
		return webId.ToString("N").ToUpper(CultureInfo.InvariantCulture) + guid.ToString("N").ToUpper(CultureInfo.InvariantCulture);
	}

	private static string SerializePagingToken(long pagingToken)
	{
		string result = string.Empty;
		if (pagingToken > 0)
		{
			result = pagingToken.ToString(CultureInfo.InvariantCulture);
		}
		return result;
	}

	private static long DeserializePagingToken(string serializedPagingToken)
	{
		long result = 0L;
		if (!string.IsNullOrWhiteSpace(serializedPagingToken) && !long.TryParse(serializedPagingToken, out result))
		{
			result = 0L;
			ULS.SendTraceTag(901206u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "DeserializePagingToken : Invalid token : {0}.", serializedPagingToken);
		}
		return result;
	}
}
