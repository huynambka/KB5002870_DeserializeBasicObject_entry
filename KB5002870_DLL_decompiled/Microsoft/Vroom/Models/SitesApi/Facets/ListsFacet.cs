using System.Collections.Generic;

namespace Microsoft.Vroom.Models.SitesApi.Facets;

public class ListsFacet : CollectionFacet<List>
{
	public ListsFacet()
	{
	}

	public ListsFacet(IEnumerable<List> initialItems)
	{
		((Collection<List>)(object)this).AddRange(initialItems);
	}
}
