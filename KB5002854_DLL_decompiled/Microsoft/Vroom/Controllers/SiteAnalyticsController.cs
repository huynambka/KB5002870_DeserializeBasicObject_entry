using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.ModelBinding;
using System.Web.OData.Query;
using System.Web.OData.Routing;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Application.Routing;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Attributes;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Models.SitesApi;
using Microsoft.Vroom.Providers;

namespace Microsoft.Vroom.Controllers;

internal class SiteAnalyticsController : VroomControllerBase
{
	private readonly ISPSiteAnalyticsProvider siteAnalyticsProvider;

	public SiteAnalyticsController(ISPSiteAnalyticsProvider siteAnalyticsProvider)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)siteAnalyticsProvider, "siteAnalyticsProvider");
		this.siteAnalyticsProvider = siteAnalyticsProvider;
	}

	[HttpGet]
	[ODataRoute("sites({siteKey})/analytics/allTime")]
	public async Task<IHttpActionResult> GetSiteAnalyticsAllTimeAsync([ModelBinder] IResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions)
	{
		ResourceHandle resolvedHandle = (ResourceHandle)(object)resourceHandle;
		return (IHttpActionResult)(object)((VroomControllerBase)this).Ok<ItemActivityStat>(await siteAnalyticsProvider.GetSiteAnalyticsAllTimeAsync(resolvedHandle, queryOptions), (IResponsePathBuilder)null, (string)null, (string)null, true);
	}

	[HttpGet]
	[ODataRoute("sites({siteKey})/analytics/lastSevenDays")]
	public async Task<IHttpActionResult> GetSiteAnalyticsLastSevenDaysAsync([ModelBinder] IResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions)
	{
		ResourceHandle resolvedHandle = (ResourceHandle)(object)resourceHandle;
		return (IHttpActionResult)(object)((VroomControllerBase)this).Ok<ItemActivityStat>(await siteAnalyticsProvider.GetSiteAnalyticsLastSevenDaysAsync(resolvedHandle, queryOptions), (IResponsePathBuilder)null, (string)null, (string)null, true);
	}

	[HttpGet]
	[ODataRoute("sites({siteKey})/oneDrive.getActivitiesByInterval")]
	[Operation(Name = "getActivitiesByInterval", ReturnType = typeof(IEnumerable<ItemActivityStat>), ApplyToType = typeof(Site))]
	public async Task<IHttpActionResult> GetSiteActivitiesByIntervalAsync([ModelBinder] IResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions)
	{
		ResourceHandle resolvedHandle = (ResourceHandle)(object)resourceHandle;
		return (IHttpActionResult)(object)((VroomControllerBase)this).Ok<ItemActivityStatsFacet>(await siteAnalyticsProvider.GetSiteActivitiesByIntervalAsync(resolvedHandle, queryOptions), (IResponsePathBuilder)null, (string)null, (string)null, true);
	}

	[HttpGet]
	[ODataRoute("sites({siteKey})/oneDrive.search")]
	[Operation(Name = "search", ReturnType = typeof(IEnumerable<Item>), ApplyToType = typeof(Site))]
	public async Task<IHttpActionResult> GetSiteAnalyticsSearchAsync([ModelBinder] IResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions)
	{
		ResourceHandle resolvedHandle = (ResourceHandle)(object)resourceHandle;
		return (IHttpActionResult)(object)((VroomControllerBase)this).Ok<ItemsFacet>(await siteAnalyticsProvider.GetSiteAnalyticsSearchAsync(resolvedHandle, queryOptions), (IResponsePathBuilder)null, (string)null, (string)null, true);
	}
}
