using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Analytics;

[ClientCallableType(Name = "UsageAnalytics", ServerTypeId = "{1B61778A-CEC2-49BF-B9CC-1264B133307F}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UsageAnalytics
{
	private SPSite m_site;

	private SearchServiceApplicationProxy m_searchAppProxy;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public UsageAnalytics(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_site = site;
		m_searchAppProxy = null;
	}

	private void EnsureSearchServiceApplicationProxy()
	{
		if ((SPPersistedObject)(object)m_searchAppProxy != (SPPersistedObject)null)
		{
			return;
		}
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(m_site);
			if (context != (SPServiceContext)null)
			{
				ref SearchServiceApplicationProxy searchAppProxy = ref m_searchAppProxy;
				SPServiceApplicationProxy defaultProxy = context.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
				searchAppProxy = (SearchServiceApplicationProxy)(object)((defaultProxy is SearchServiceApplicationProxy) ? defaultProxy : null);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1394130u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "Exception while getting search service application proxy: {0} {1}", ex.Message, ex.StackTrace);
			throw;
		}
	}

	private static bool AllowAnoymousRead(Guid tenantId, int eventType)
	{
		if (tenantId != Guid.Empty && !AnalyticsEventTypeDefinition.IsCustomEventTypeId(eventType))
		{
			tenantId = Guid.Empty;
		}
		return false;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public AnalyticsItemData GetAnalyticsItemData(int eventType, SPListItem listItem)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		EnsureSearchServiceApplicationProxy();
		Guid guid = ((m_site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(m_site.SiteSubscription.Id) : Guid.Empty);
		if (SearchCommon.IsUserAnonymous && !AllowAnoymousRead(guid, eventType))
		{
			return null;
		}
		string text = SPUrlUtility.CombineUrl(listItem.Web.Url, listItem.Url);
		return m_searchAppProxy.GetAnalyticsItemData(eventType, guid, m_site.ID, text);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public AnalyticsItemData GetAnalyticsItemDataForApplicationEventType(Guid appEventType, SPListItem listItem)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		EnsureSearchServiceApplicationProxy();
		Guid guid = ((m_site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(m_site.SiteSubscription.Id) : Guid.Empty);
		string text = SPUrlUtility.CombineUrl(listItem.Web.Url, listItem.Url);
		int customEventTypeIdFromApplicationEventTypeId = AnalyticsTenantConfig.GetCustomEventTypeIdFromApplicationEventTypeId(m_searchAppProxy, guid, appEventType);
		if (SearchCommon.IsUserAnonymous && !AllowAnoymousRead(guid, customEventTypeIdFromApplicationEventTypeId))
		{
			return null;
		}
		return m_searchAppProxy.GetAnalyticsItemData(customEventTypeIdFromApplicationEventTypeId, guid, m_site.ID, text);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void DeleteStandardEventUsageData(int eventType)
	{
		if (!m_site.RootWeb.CurrentUser.IsSiteAdmin && !SPFarm.Local.CurrentUserIsAdministrator(true))
		{
			throw new UnauthorizedAccessException();
		}
		EnsureSearchServiceApplicationProxy();
		Guid guid = ((m_site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(m_site.SiteSubscription.Id) : Guid.Empty);
		m_searchAppProxy.DeleteStandardEventUsageDataForSite(guid, m_site.ID, eventType);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void DeleteCustomEventUsageData(Guid appEventTypeId)
	{
		if (!m_site.RootWeb.CurrentUser.IsSiteAdmin && !SPFarm.Local.CurrentUserIsAdministrator(true))
		{
			throw new UnauthorizedAccessException();
		}
		EnsureSearchServiceApplicationProxy();
		Guid guid = ((m_site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(m_site.SiteSubscription.Id) : Guid.Empty);
		m_searchAppProxy.DeleteCustomEventUsageDataForSite(guid, m_site.ID, appEventTypeId);
	}
}
