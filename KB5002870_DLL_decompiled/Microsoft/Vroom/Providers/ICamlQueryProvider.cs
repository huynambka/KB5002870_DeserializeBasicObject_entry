using System.Collections.Generic;
using System.Web.OData.Query;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Models.SitesApi;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Providers;

internal interface ICamlQueryProvider
{
	ISPQuery BuildQuery(ResourceHandle resourceHandle, IEnumerable<string> viewFields);

	ISPQuery BuildQuery(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions);

	ISPQuery BuildQuery(ListItemKey listItemKey, ODataQueryOptions<ListItem> queryOptions);

	ISPQuery BuildQueryForChildren(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions);

	ISPQuery BuildQueryForChildren(ODataQueryOptions<ListItem> queryOptions);
}
