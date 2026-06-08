using System.Collections.Generic;

namespace Microsoft.Vroom.Models.SitesApi.Facets;

public class ListItemsFacet : CollectionFacet<ListItem>
{
	public ListItemsFacet()
	{
	}

	public ListItemsFacet(IEnumerable<ListItem> initialItems)
	{
		((Collection<ListItem>)(object)this).AddRange(initialItems);
	}
}
