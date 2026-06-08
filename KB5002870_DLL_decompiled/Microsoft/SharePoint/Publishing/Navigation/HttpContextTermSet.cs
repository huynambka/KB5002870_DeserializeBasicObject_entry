using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

internal class HttpContextTermSet
{
	private readonly HttpContextTerm[] contextTerms;

	private readonly CachedNavigationTermSetData termSetData;

	internal readonly Dictionary<string, bool> UserHasRightsByPageUrl;

	private bool[] verifiedSafeForClient = new bool[2];

	private bool isInitializedForSmallSites;

	private HttpContextTermSet(CachedNavigationTermSetData termSetData)
	{
		this.termSetData = termSetData;
		contextTerms = new HttpContextTerm[termSetData.TreeNodeCount];
		UserHasRightsByPageUrl = new Dictionary<string, bool>(termSetData.TreeNodeCount);
	}

	public static NavigationTermSetView GetFrozenViewWithCache(NavigationTermSetView sourceView, CachedNavigationTermSetData termSetData)
	{
		HttpContextTermSet contextTermSet = sourceView.contextTermSet;
		if (contextTermSet != null && contextTermSet.termSetData == termSetData)
		{
			if (!sourceView.IsFrozen)
			{
				throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
			}
			return sourceView;
		}
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			if (ClientServiceOperationContext.Current != null)
			{
				throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
			}
			return sourceView.GetAsFrozen();
		}
		string cachedHttpContextId = sourceView.GetCachedHttpContextId();
		cachedHttpContextId += termSetData.CacheId.ToString(CultureInfo.InvariantCulture);
		contextTermSet = current.Items[cachedHttpContextId] as HttpContextTermSet;
		if (contextTermSet == null)
		{
			contextTermSet = new HttpContextTermSet(termSetData);
			current.Items[cachedHttpContextId] = contextTermSet;
		}
		else if (contextTermSet.termSetData != termSetData)
		{
			throw new InvalidOperationException(Resources.GetString("GeneralInvalidObjectState"));
		}
		int num = ((sourceView.ExcludeTermsByPermissions && sourceView.ExcludeDeprecatedTerms) ? 1 : 0);
		if (!contextTermSet.verifiedSafeForClient[num])
		{
			RequireSafeViewSettings(sourceView, termSetData);
			contextTermSet.verifiedSafeForClient[num] = true;
		}
		NavigationTermSetView copy = sourceView.GetCopy();
		copy.contextTermSet = contextTermSet;
		copy.Freeze();
		return copy;
	}

	private static void RequireSafeViewSettings(NavigationTermSetView view, CachedNavigationTermSetData termSetData)
	{
		if (ClientServiceOperationContext.Current != null && !TaxonomyNavigation.IsElevatedForCsom)
		{
			if (!IsViewSafeForClient(view, termSetData))
			{
				throw new UnauthorizedAccessException();
			}
			ULS.SendTraceTag(2487492u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Verified that view is safe for Client OM (TermStoreId={0} TermSetId={1})", termSetData.TermSetId, termSetData.TermSetId);
		}
	}

	private static bool IsViewSafeForClient(NavigationTermSetView view, CachedNavigationTermSetData termSetData)
	{
		SPWeb val = CommonUtility.TryGetCurrentContextWeb();
		if (val == null)
		{
			ULS.SendTraceTag(2487493u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "User is not authorized to disable navigation security trimming (TermStoreId={0} TermSetId={1}) because there is no context web", termSetData.TermSetId, termSetData.TermSetId);
			return false;
		}
		NavigationTermSetAttachedWeb attachedWeb = termSetData.AttachedWeb;
		if (attachedWeb == null)
		{
			ULS.SendTraceTag(2487494u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "User is not authorized to disable navigation security trimming (TermStoreId={0} TermSetId={1}) because there is no attached web", termSetData.TermSetId, termSetData.TermSetId);
			return false;
		}
		if (TaxonomyNavigation.DoesUserHaveNavigationAuthorPermissions(attachedWeb.SiteId, attachedWeb.WebId, val))
		{
			return true;
		}
		if (!view.ExcludeTermsByPermissions || !view.ExcludeDeprecatedTerms)
		{
			ULS.SendTraceTag(2487495u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "User is not authorized to disable navigation security trimming (TermStoreId={0} TermSetId={1}) by disabling exclusions", termSetData.TermSetId, termSetData.TermSetId);
			return false;
		}
		if (view.WebId != attachedWeb.WebId)
		{
			ULS.SendTraceTag(2487496u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "User is not authorized to disable navigation security trimming (TermStoreId={0} TermSetId={1}) by changing the WebId", termSetData.TermSetId, termSetData.TermSetId);
			return false;
		}
		if (!StringComparer.OrdinalIgnoreCase.Equals(view.ServerRelativeSiteUrl, val.Site.ServerRelativeUrl))
		{
			ULS.SendTraceTag(2487497u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "User is not authorized to disable navigation security trimming (TermStoreId={0} TermSetId={1}) by changing the ServerRelativeSiteUrl", termSetData.TermSetId, termSetData.TermSetId);
			return false;
		}
		CachedAreaLookupBase cachedAreaLookupBase = new CachedAreaLookupBase(val.Site, view.WebId);
		ICachedArea cachedAreaOrException = cachedAreaLookupBase.GetCachedAreaOrException();
		if (!StringComparer.OrdinalIgnoreCase.Equals(view.ServerRelativeWebUrl, cachedAreaOrException.Url))
		{
			ULS.SendTraceTag(2487498u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "User is not authorized to disable navigation security trimming (TermStoreId={0} TermSetId={1}) by changing the ServerRelativeWebUrl", termSetData.TermSetId, termSetData.TermSetId);
			return false;
		}
		return true;
	}

	public HttpContextTerm GetContextTerm(CachedNavigationTerm term)
	{
		int treeNodeIndex = term.TreeNodeIndex;
		HttpContextTerm httpContextTerm = contextTerms[treeNodeIndex];
		if (httpContextTerm == null)
		{
			httpContextTerm = new HttpContextTerm();
			contextTerms[treeNodeIndex] = httpContextTerm;
		}
		return httpContextTerm;
	}

	internal bool? DoesUserHaveRights(string pageUrl, SPWeb webForSmallBusinessCheck)
	{
		bool? result = null;
		bool value = false;
		if (UserHasRightsByPageUrl.TryGetValue(pageUrl, out value))
		{
			result = value;
		}
		else if (webForSmallBusinessCheck != null)
		{
			SPSite site = webForSmallBusinessCheck.Site;
			if (site.IsSmallBusinessWebsite())
			{
				result = DoesUserHaveRightsCore(pageUrl, webForSmallBusinessCheck);
			}
		}
		return result;
	}

	private bool DoesUserHaveRightsCore(string pageUrl, SPWeb webForSmallBusinessCheck)
	{
		bool result = false;
		if (!isInitializedForSmallSites)
		{
			InitializeForSmallSites(webForSmallBusinessCheck);
		}
		bool value = false;
		if (UserHasRightsByPageUrl.TryGetValue(pageUrl, out value))
		{
			result = value;
		}
		return result;
	}

	private void InitializeForSmallSites(SPWeb web)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		if (isInitializedForSmallSites)
		{
			return;
		}
		int num = 2;
		SPMonitoredScope val = new SPMonitoredScope("InitializeForSmallSites", 50u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(num) });
		try
		{
			ICacheManager manager = CacheManagerFactory.GetManager(web.Site);
			ICachedArea cachedArea = manager.ObjectFactory.CreateWebFromWebId(web.ID);
			SPList list = web.Lists[cachedArea.PagesListId];
			ContentIterator contentIterator = new ContentIterator();
			int totalPagesProcessed = 0;
			contentIterator.ProcessListItems(list, checked(delegate(SPListItem item)
			{
				string key = CommonUtilities.ConcatUrls(web.ServerRelativeUrl, item.Url);
				UserHasRightsByPageUrl[key] = true;
				totalPagesProcessed++;
			}), delegate(SPListItem item, Exception ex)
			{
				ULS.SendTraceTag(2156318u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Unable to process item {0} due to exception : {1}.", (item == null) ? "(unknown)" : item.Url, ex);
				return true;
			});
			ULS.SendTraceTag(2156319u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Total pages successfully obtained from the pages list : {0}", totalPagesProcessed);
			isInitializedForSmallSites = true;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
