using System.Collections.Generic;

namespace Microsoft.Vroom.Models.SitesApi.Facets;

public class ColumnDefinitionsFacet : CollectionFacet<ColumnDefinition>
{
	public ColumnDefinitionsFacet()
	{
	}

	public ColumnDefinitionsFacet(IEnumerable<ColumnDefinition> initialItems)
	{
		((Collection<ColumnDefinition>)(object)this).AddRange(initialItems);
	}
}
