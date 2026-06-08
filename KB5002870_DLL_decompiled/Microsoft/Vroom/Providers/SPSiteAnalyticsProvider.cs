using System;
using System.Threading.Tasks;
using System.Web.OData.Query;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Providers;

internal class SPSiteAnalyticsProvider : ISPSiteAnalyticsProvider
{
	public Task<ItemActivityStat> GetSiteAnalyticsLastSevenDaysAsync(ResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions)
	{
		ISPSite site = resourceHandle.GetSite();
		ISPWeb web = resourceHandle.GetWeb();
		ItemActivityStat result = AnalyticsHelper.RetrieveActivityStats(isSiteApi: true, resourceHandle.DriveKey.SiteKey.SiteId, resourceHandle.DriveKey.SiteKey.WebId, Guid.Empty, Guid.Empty, AnalyticsHelper.GetTenantIdFromSiteSubscriptionId(), "LastSevenDaysAnalyticsStats", web.WebTemplateId, site.GroupId, ((ODataQueryOptions)queryOptions).Request, web, null);
		return Task.FromResult<ItemActivityStat>(result);
	}

	public Task<ItemActivityStat> GetSiteAnalyticsAllTimeAsync(ResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions)
	{
		ISPSite site = resourceHandle.GetSite();
		ISPWeb web = resourceHandle.GetWeb();
		ItemActivityStat result = AnalyticsHelper.RetrieveActivityStats(isSiteApi: true, resourceHandle.DriveKey.SiteKey.SiteId, resourceHandle.DriveKey.SiteKey.WebId, Guid.Empty, Guid.Empty, AnalyticsHelper.GetTenantIdFromSiteSubscriptionId(), "AllTimeAnalyticsStats", web.WebTemplateId, site.GroupId, ((ODataQueryOptions)queryOptions).Request, web, null);
		return Task.FromResult<ItemActivityStat>(result);
	}

	public Task<ItemsFacet> GetSiteAnalyticsSearchAsync(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions)
	{
		ISPSite site = resourceHandle.GetSite();
		ISPWeb web = resourceHandle.GetWeb();
		ItemsFacet result = AnalyticsHelper.SearchItemsWithAnalytics(isSiteApi: true, resourceHandle.DriveKey.SiteKey.SiteId, resourceHandle.DriveKey.SiteKey.WebId, Guid.Empty, web.WebTemplateId, site.GroupId, AnalyticsHelper.GetTenantIdFromSiteSubscriptionId(), (ODataQueryOptions)(object)queryOptions, web);
		return Task.FromResult<ItemsFacet>(result);
	}

	public Task<ItemActivityStatsFacet> GetSiteActivitiesByIntervalAsync(ResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions)
	{
		ISPSite site = resourceHandle.GetSite();
		ISPWeb web = resourceHandle.GetWeb();
		ItemActivityStatsFacet activitiesByInterval = AnalyticsHelper.GetActivitiesByInterval(isSiteApi: true, resourceHandle.DriveKey.SiteKey.SiteId, resourceHandle.DriveKey.SiteKey.WebId, Guid.Empty, Guid.Empty, AnalyticsHelper.GetTenantIdFromSiteSubscriptionId(), web.WebTemplateId, site.GroupId, ((ODataQueryOptions)queryOptions).Request, web, null);
		return Task.FromResult<ItemActivityStatsFacet>(activitiesByInterval);
	}
}
