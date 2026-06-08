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

[ODataRoutePrefix("sites({siteKey})")]
[ODataRoutePrefix("sites({siteKey})/oneDrive.getByPath(path={pathKey})")]
internal class ListItemAnalyticsController : VroomControllerBase
{
	private ISPListItemAnalyticsProvider listItemAnalyticsProvider;

	public ListItemAnalyticsController(ISPListItemAnalyticsProvider listItemAnalyticsProvider)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)listItemAnalyticsProvider, "listItemAnalyticsProvider");
		this.listItemAnalyticsProvider = listItemAnalyticsProvider;
	}

	[HttpGet]
	[ODataRoute("lists({listKey})/items({listItemKey})/analytics/allTime")]
	public async Task<IHttpActionResult> GetListItemAnaltyicsAllTimeAsync([ModelBinder] IResourceHandle resourceHandle, ODataQueryOptions<ListItem> queryOptions)
	{
		ResourceHandle resolvedHandle = (ResourceHandle)(object)resourceHandle;
		return (IHttpActionResult)(object)((VroomControllerBase)this).Ok<ItemActivityStat>(await listItemAnalyticsProvider.GetListItemAnalyticsAllTimeAsync(resolvedHandle, queryOptions), (IResponsePathBuilder)null, (string)null, (string)null, true);
	}

	[HttpGet]
	[ODataRoute("lists({listKey})/items({listItemKey})/analytics/lastSevenDays")]
	public async Task<IHttpActionResult> GetListItemAnaltyicsLastSevenDaysAsync([ModelBinder] IResourceHandle resourceHandle, ODataQueryOptions<ListItem> queryOptions)
	{
		ResourceHandle resolvedHandle = (ResourceHandle)(object)resourceHandle;
		return (IHttpActionResult)(object)((VroomControllerBase)this).Ok<ItemActivityStat>(await listItemAnalyticsProvider.GetListItemAnalyticsLastSevenDaysAsync(resolvedHandle, queryOptions), (IResponsePathBuilder)null, (string)null, (string)null, true);
	}

	[HttpGet]
	[ODataRoute("lists({listKey})/items({listItemKey})/oneDrive.getActivitiesByInterval")]
	[Operation(Name = "getActivitiesByInterval", ReturnType = typeof(IEnumerable<ItemActivityStat>), ApplyToType = typeof(ListItem))]
	public async Task<IHttpActionResult> GetListItemActivitiesByIntervalAsync([ModelBinder] IResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions)
	{
		ResourceHandle resolvedHandle = (ResourceHandle)(object)resourceHandle;
		return (IHttpActionResult)(object)((VroomControllerBase)this).Ok<ItemActivityStatsFacet>(await listItemAnalyticsProvider.GetListItemActivitiesByIntervalAsync(resolvedHandle, queryOptions), (IResponsePathBuilder)null, (string)null, (string)null, true);
	}
}
