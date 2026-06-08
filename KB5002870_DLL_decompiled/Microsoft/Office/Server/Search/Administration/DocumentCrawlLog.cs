using System;
using System.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Administration;

[ClientCallableType(Name = "DocumentCrawlLog", ServerTypeId = "{5c5cfd42-0712-4c00-ae49-23b33ba34ecc}")]
public class DocumentCrawlLog
{
	private SPSite site;

	private SearchServiceApplicationProxy searchAppProxy;

	private SearchObjectOwner owner;

	private SearchObjectAccessChecker accessChecker;

	[ClientCallable]
	public DocumentCrawlLog(SPSite site)
	{
		if (site.RootWeb == null)
		{
			throw new ArgumentException("site.RootWeb is null.");
		}
		this.site = site;
		searchAppProxy = null;
		SPContext context = SPContext.GetContext(site.RootWeb);
		SearchObjectLevel lowestLevelToUse = SearchObjectLevel.SPWeb;
		if (context.Site != null)
		{
			lowestLevelToUse = SearchObjectLevel.SPSite;
		}
		if (context.SiteSubscription != null)
		{
			lowestLevelToUse = SearchObjectLevel.SPSiteSubscription;
		}
		owner = new SearchObjectOwner(lowestLevelToUse, site.RootWeb);
		accessChecker = new SearchObjectAccessChecker();
	}

	[ClientCallable]
	public DataTable GetCrawledUrls(bool getCountOnly, long maxRows, string queryString, bool isLike, int contentSourceID, int errorLevel, int errorID, DateTime startDateTime, DateTime endDateTime)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		EnsureSearchServiceApplicationProxy();
		if ((int)site.Zone != 0 && Uri.TryCreate(queryString, UriKind.Absolute, out var result))
		{
			ULS.SendTraceTag(2491345u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Current zone is [{0}]. Rewriting queryString", site.Zone);
			queryString = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(result, (SPUrlZone?)(SPUrlZone)0).AbsoluteUri;
		}
		DataTable crawledUrls = searchAppProxy.GetCrawledUrls(site, getCountOnly, maxRows, queryString, isLike, contentSourceID, errorLevel, errorID, startDateTime, endDateTime, -1, -1, orderByLastRepositoryModifiedTime: false);
		if ((int)site.Zone != 0)
		{
			ULS.SendTraceTag(2491346u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Current zone is [{0}]. Rewriting result URLs", site.Zone);
			foreach (DataRow row in crawledUrls.Rows)
			{
				string uriString = row[CrawlLog.Strings.FullUrl] as string;
				if (Uri.TryCreate(uriString, UriKind.Absolute, out var result2))
				{
					row[CrawlLog.Strings.FullUrl] = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(result2, (SPUrlZone?)site.Zone).AbsoluteUri;
				}
			}
		}
		return crawledUrls;
	}

	private void EnsureSearchServiceApplicationProxy()
	{
		if ((SPPersistedObject)(object)searchAppProxy != (SPPersistedObject)null)
		{
			return;
		}
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(site);
			if (context != (SPServiceContext)null)
			{
				searchAppProxy = context.GetDefaultProxy(typeof(SearchServiceApplicationProxy)) as SearchServiceApplicationProxy;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1360391u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Exception while getting search service application proxy: {0} {1}", ex.Message, ex.StackTrace);
			throw ex;
		}
	}
}
