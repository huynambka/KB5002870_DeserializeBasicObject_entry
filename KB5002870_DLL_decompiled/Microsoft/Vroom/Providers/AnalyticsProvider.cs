using System;
using System.Threading.Tasks;
using System.Web.OData.Query;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Providers;

internal class AnalyticsProvider : AnalyticsProviderBase<ResourceHandle>
{
	protected override Task<ItemsFacet> SearchAsync(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions)
	{
		ISPSite site = resourceHandle.GetSite();
		ISPWeb web = resourceHandle.GetWeb();
		ISPList list = resourceHandle.GetList();
		ItemsFacet result = AnalyticsHelper.SearchItemsWithAnalytics(isSiteApi: false, site.Id, web.Id, list.Id, web.WebTemplateId, site.GroupId, AnalyticsHelper.GetTenantIdFromSiteSubscriptionId(), (ODataQueryOptions)(object)queryOptions, web);
		return Task.FromResult<ItemsFacet>(result);
	}

	protected override Task<ItemsFacet> GetPopularItemsAsync(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions)
	{
		ItemsFacet popularItems = AnalyticsHelper.GetPopularItems(resourceHandle.DriveKey.SiteKey.SiteId, AnalyticsHelper.GetTenantIdFromSiteSubscriptionId(), (ODataQueryOptions)(object)queryOptions);
		return Task.FromResult<ItemsFacet>(popularItems);
	}

	protected override Task<ItemActivityStatsFacet> GetActivitiesByIntervalAsync(ResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions)
	{
		ISPSite site = resourceHandle.GetSite();
		ISPWeb web = resourceHandle.GetWeb();
		Guid itemGuid = AnalyticsHelper.GetItemGuid(resourceHandle, web, isSiteApi: false);
		ItemActivityStatsFacet activitiesByInterval = AnalyticsHelper.GetActivitiesByInterval(isSiteApi: false, resourceHandle.DriveKey.SiteKey.SiteId, resourceHandle.DriveKey.SiteKey.WebId, resourceHandle.DriveKey.ListKey.ListId, itemGuid, AnalyticsHelper.GetTenantIdFromSiteSubscriptionId(), web.WebTemplateId, site.GroupId, ((ODataQueryOptions)queryOptions).Request, web, null);
		return Task.FromResult<ItemActivityStatsFacet>(activitiesByInterval);
	}

	protected override Task<ItemActivityStat> GetAnalyticsAllTimeAsync(ResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions)
	{
		ISPSite site = resourceHandle.GetSite();
		ISPWeb web = resourceHandle.GetWeb();
		Guid itemGuid = AnalyticsHelper.GetItemGuid(resourceHandle, web, isSiteApi: false);
		ItemActivityStat result = AnalyticsHelper.RetrieveActivityStats(isSiteApi: false, resourceHandle.DriveKey.SiteKey.SiteId, resourceHandle.DriveKey.SiteKey.WebId, resourceHandle.DriveKey.ListKey.ListId, itemGuid, AnalyticsHelper.GetTenantIdFromSiteSubscriptionId(), "AllTimeAnalyticsStats", web.WebTemplateId, site.GroupId, ((ODataQueryOptions)queryOptions).Request, web, null);
		return Task.FromResult<ItemActivityStat>(result);
	}

	protected override Task<ItemActivityStat> GetAnalyticsLastSevenDaysAsync(ResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions)
	{
		ISPSite site = resourceHandle.GetSite();
		ISPWeb web = resourceHandle.GetWeb();
		Guid itemGuid = AnalyticsHelper.GetItemGuid(resourceHandle, web, isSiteApi: false);
		ItemActivityStat result = AnalyticsHelper.RetrieveActivityStats(isSiteApi: false, resourceHandle.DriveKey.SiteKey.SiteId, resourceHandle.DriveKey.SiteKey.WebId, resourceHandle.DriveKey.ListKey.ListId, itemGuid, AnalyticsHelper.GetTenantIdFromSiteSubscriptionId(), "LastSevenDaysAnalyticsStats", web.WebTemplateId, site.GroupId, ((ODataQueryOptions)queryOptions).Request, web, null);
		return Task.FromResult<ItemActivityStat>(result);
	}
}
