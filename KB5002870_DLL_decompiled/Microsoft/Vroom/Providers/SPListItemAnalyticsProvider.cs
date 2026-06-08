using System;
using System.Threading.Tasks;
using System.Web.OData.Query;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Models.SitesApi;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Providers;

internal class SPListItemAnalyticsProvider : ISPListItemAnalyticsProvider
{
	public Task<ItemActivityStatsFacet> GetListItemActivitiesByIntervalAsync(ResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions)
	{
		ISPSite site = resourceHandle.GetSite();
		ISPWeb web = resourceHandle.GetWeb();
		Guid itemGuid = AnalyticsHelper.GetItemGuid(resourceHandle, web, isSiteApi: true);
		ItemActivityStatsFacet activitiesByInterval = AnalyticsHelper.GetActivitiesByInterval(isSiteApi: true, resourceHandle.DriveKey.SiteKey.SiteId, resourceHandle.DriveKey.SiteKey.WebId, resourceHandle.DriveKey.ListKey.ListId, itemGuid, AnalyticsHelper.GetTenantIdFromSiteSubscriptionId(), web.WebTemplateId, site.GroupId, ((ODataQueryOptions)queryOptions).Request, web, null);
		return Task.FromResult<ItemActivityStatsFacet>(activitiesByInterval);
	}

	public Task<ItemActivityStat> GetListItemAnalyticsLastSevenDaysAsync(ResourceHandle resourceHandle, ODataQueryOptions<ListItem> queryOptions)
	{
		ISPSite site = resourceHandle.GetSite();
		ISPWeb web = resourceHandle.GetWeb();
		Guid itemGuid = AnalyticsHelper.GetItemGuid(resourceHandle, web, isSiteApi: true);
		ItemActivityStat result = AnalyticsHelper.RetrieveActivityStats(isSiteApi: true, resourceHandle.DriveKey.SiteKey.SiteId, resourceHandle.DriveKey.SiteKey.WebId, resourceHandle.DriveKey.ListKey.ListId, itemGuid, AnalyticsHelper.GetTenantIdFromSiteSubscriptionId(), "LastSevenDaysAnalyticsStats", web.WebTemplateId, site.GroupId, ((ODataQueryOptions)queryOptions).Request, web, null);
		return Task.FromResult<ItemActivityStat>(result);
	}

	public Task<ItemActivityStat> GetListItemAnalyticsAllTimeAsync(ResourceHandle resourceHandle, ODataQueryOptions<ListItem> queryOptions)
	{
		ISPSite site = resourceHandle.GetSite();
		ISPWeb web = resourceHandle.GetWeb();
		Guid itemGuid = AnalyticsHelper.GetItemGuid(resourceHandle, web, isSiteApi: true);
		ItemActivityStat result = AnalyticsHelper.RetrieveActivityStats(isSiteApi: true, resourceHandle.DriveKey.SiteKey.SiteId, resourceHandle.DriveKey.SiteKey.WebId, resourceHandle.DriveKey.ListKey.ListId, itemGuid, AnalyticsHelper.GetTenantIdFromSiteSubscriptionId(), "AllTimeAnalyticsStats", web.WebTemplateId, site.GroupId, ((ODataQueryOptions)queryOptions).Request, web, null);
		return Task.FromResult<ItemActivityStat>(result);
	}
}
