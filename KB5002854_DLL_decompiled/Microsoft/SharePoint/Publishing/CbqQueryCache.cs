using System;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.Caching;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CbqQueryCache
{
	internal class CbqQueryInfo
	{
		public CbqQueryVersionInfo checkoutVersion;

		public CbqQueryVersionInfo minorVersion;

		public CbqQueryVersionInfo majorVersion;

		public bool checkoutVersionCached;

		public bool minorVersionCached;

		public bool majorVersionCached;

		public Guid scopeId;

		public string pageCheckedOutBy;

		public DraftVisibilityType draftVersionVisibility;
	}

	private enum UserViewPerm
	{
		CacheMiss,
		CheckedOut,
		Minor,
		Major,
		None
	}

	private string webUrl;

	private Guid pageGuid;

	private Guid webpartGuid;

	private bool queryCacheMiss;

	private CbqQueryInfo queryInfo;

	private Cache feedCache;

	private int feedCacheTime;

	private string queryString;

	private CbqQueryVersionInfo userQueryVersionInfo;

	public CbqQueryVersionInfo UserQueryVersionInfo => userQueryVersionInfo;

	public CbqQueryCache(Cache feed, string web, Guid page, Guid webpart, int cacheTime, string query)
	{
		webUrl = web;
		pageGuid = page;
		webpartGuid = webpart;
		feedCache = feed;
		feedCacheTime = cacheTime;
		queryString = query;
		FetchCbqQueryInfoFromCache();
		userQueryVersionInfo = FetchUserCbqQuery();
	}

	private SPBasePermissions RequiredRightsForDraftVersion()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected I4, but got Unknown
		DraftVisibilityType draftVersionVisibility = queryInfo.draftVersionVisibility;
		return (SPBasePermissions)((int)draftVersionVisibility switch
		{
			2 => 16, 
			1 => 4, 
			0 => 32, 
			_ => long.MaxValue, 
		});
	}

	private string GuidToQueryInfoKey()
	{
		return queryString;
	}

	private void FetchCbqQueryInfoFromCache()
	{
		string key = GuidToQueryInfoKey();
		queryInfo = (CbqQueryInfo)feedCache.Get(key);
		queryCacheMiss = queryInfo == null;
		if (queryInfo == null)
		{
			queryInfo = new CbqQueryInfo();
			FetchCbqQueryInfoFromPage(userKnownCanSeeDraft: false);
			feedCache.Insert(key, queryInfo, null, DateTime.Now.AddSeconds(feedCacheTime), TimeSpan.Zero);
		}
	}

	private void FetchCbqQueryInfoFromPage(bool userKnownCanSeeDraft)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		SPSite site = SPContext.Current.Site;
		SPWeb val = site.OpenWeb(webUrl);
		try
		{
			SPFile file = val.GetFile(pageGuid);
			if (file.Item == null)
			{
				throw new UnauthorizedAccessException();
			}
			queryInfo.scopeId = ((SPSecurableObject)file.Item).RoleAssignments.Id;
			SPList val2 = val.Lists[file.ParentFolder.ContainingDocumentLibrary];
			queryInfo.draftVersionVisibility = val2.DraftVersionVisibility;
			if ((int)file.CheckOutType != 2)
			{
				try
				{
					queryInfo.pageCheckedOutBy = file.CheckedOutBy.Sid;
				}
				catch (SPException)
				{
					queryInfo.pageCheckedOutBy = CommonUtilities.GetCheckoutUserName(file);
				}
			}
			else
			{
				queryInfo.pageCheckedOutBy = string.Empty;
			}
			ContentByQueryWebPart contentByQueryWebPart = FetchCbq(file);
			if (!contentByQueryWebPart.FeedEnabled)
			{
				throw new InvalidOperationException();
			}
			CbqQueryVersionInfo cbqQueryVersionInfo = contentByQueryWebPart.BuildCbqQueryVersionInfo();
			if (val.CurrentUser != null && val.CurrentUser.Sid == queryInfo.pageCheckedOutBy)
			{
				queryInfo.checkoutVersion = cbqQueryVersionInfo;
				queryInfo.checkoutVersionCached = true;
				return;
			}
			if (file.MinorVersion != 0)
			{
				queryInfo.minorVersion = cbqQueryVersionInfo;
				queryInfo.minorVersionCached = true;
				return;
			}
			queryInfo.majorVersion = cbqQueryVersionInfo;
			queryInfo.majorVersionCached = true;
			if (userKnownCanSeeDraft)
			{
				queryInfo.minorVersion = null;
				queryInfo.minorVersionCached = true;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private ContentByQueryWebPart FetchCbq(SPFile page)
	{
		SPLimitedWebPartManager limitedWebPartManager = page.GetLimitedWebPartManager(PersonalizationScope.Shared);
		SPLimitedWebPartCollection webParts = limitedWebPartManager.WebParts;
		WebPart webPart = webParts[webpartGuid];
		return (ContentByQueryWebPart)(object)webPart;
	}

	private CbqQueryVersionInfo FetchUserCbqQuery()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Invalid comparison between Unknown and I8
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		UserViewPerm userViewPerm = UserViewPerm.None;
		if (queryCacheMiss)
		{
			userViewPerm = UserViewPerm.CacheMiss;
		}
		else if (!HttpContext.Current.User.Identity.IsAuthenticated)
		{
			if (!queryInfo.majorVersionCached)
			{
				FetchCbqQueryInfoFromPage(userKnownCanSeeDraft: false);
			}
			userViewPerm = UserViewPerm.Major;
		}
		else if (queryInfo.pageCheckedOutBy == SPContext.Current.Web.CurrentUser.Sid)
		{
			if (!queryInfo.checkoutVersionCached)
			{
				FetchCbqQueryInfoFromPage(userKnownCanSeeDraft: false);
			}
			userViewPerm = UserViewPerm.CheckedOut;
		}
		else
		{
			ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
			SPBasePermissions effectivePermissions = managerForContextSite.AclCache.GetEffectivePermissions(queryInfo.scopeId, SPContext.Current.Web);
			if ((long)(effectivePermissions & 1) != 1)
			{
				throw new UnauthorizedAccessException();
			}
			SPBasePermissions val = RequiredRightsForDraftVersion();
			if ((SPBasePermissions)(effectivePermissions & val) == val)
			{
				if (!queryInfo.minorVersionCached)
				{
					FetchCbqQueryInfoFromPage(userKnownCanSeeDraft: true);
				}
				userViewPerm = UserViewPerm.Minor;
			}
			else
			{
				if (!queryInfo.majorVersionCached)
				{
					FetchCbqQueryInfoFromPage(userKnownCanSeeDraft: false);
				}
				userViewPerm = UserViewPerm.Major;
			}
		}
		if (userViewPerm <= UserViewPerm.CheckedOut && queryInfo.checkoutVersionCached)
		{
			return queryInfo.checkoutVersion;
		}
		if (userViewPerm <= UserViewPerm.Minor && queryInfo.minorVersionCached && queryInfo.minorVersion != null)
		{
			return queryInfo.minorVersion;
		}
		if (userViewPerm <= UserViewPerm.Major && queryInfo.majorVersionCached)
		{
			return queryInfo.majorVersion;
		}
		throw new UnauthorizedAccessException();
	}

	public DataTable GetSiteData(SPSite site)
	{
		CbqQueryVersionInfo cbqQueryVersionInfo = UserQueryVersionInfo;
		CrossListQueryCache crossListQueryCache = new CrossListQueryCache(cbqQueryVersionInfo.VersionCrossListQueryInfo);
		SiteDataResults siteDataResults = crossListQueryCache.GetSiteDataResults(site, useSpQueryOnList: true);
		return siteDataResults.Data;
	}
}
