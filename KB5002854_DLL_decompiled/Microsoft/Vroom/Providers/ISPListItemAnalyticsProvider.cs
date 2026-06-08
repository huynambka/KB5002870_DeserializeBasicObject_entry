using System.Threading.Tasks;
using System.Web.OData.Query;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Models.SitesApi;

namespace Microsoft.Vroom.Providers;

internal interface ISPListItemAnalyticsProvider
{
	Task<ItemActivityStatsFacet> GetListItemActivitiesByIntervalAsync(ResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions);

	Task<ItemActivityStat> GetListItemAnalyticsLastSevenDaysAsync(ResourceHandle resourceHandle, ODataQueryOptions<ListItem> queryOptions);

	Task<ItemActivityStat> GetListItemAnalyticsAllTimeAsync(ResourceHandle resourceHandle, ODataQueryOptions<ListItem> queryOptions);
}
