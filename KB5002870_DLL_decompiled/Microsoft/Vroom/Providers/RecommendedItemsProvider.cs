using System.Threading.Tasks;
using System.Web.OData.Query;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;

namespace Microsoft.Vroom.Providers;

internal class RecommendedItemsProvider : RecommendedItemsProviderBase<ResourceHandle>
{
	protected override async Task<ItemsFacet> GetRecommendedItemsAsync(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions)
	{
		ItemToItemBase itemToItem = new ItemToItem(resourceHandle, queryOptions);
		return await itemToItem.GetRecommendedItemsAsync();
	}
}
