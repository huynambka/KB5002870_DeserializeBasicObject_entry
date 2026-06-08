using System.Threading.Tasks;
using System.Web.OData.Query;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;

namespace Microsoft.Vroom.Providers;

internal interface ISPSiteAnalyticsProvider
{
	Task<ItemActivityStat> GetSiteAnalyticsLastSevenDaysAsync(ResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions);

	Task<ItemActivityStat> GetSiteAnalyticsAllTimeAsync(ResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions);

	Task<ItemActivityStatsFacet> GetSiteActivitiesByIntervalAsync(ResourceHandle resourceHandle, ODataQueryOptions<ItemActivityStat> queryOptions);

	Task<ItemsFacet> GetSiteAnalyticsSearchAsync(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions);
}
