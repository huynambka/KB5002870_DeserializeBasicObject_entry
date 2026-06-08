using System.Collections.Generic;

namespace Microsoft.Vroom.Models.SitesApi.Facets;

public class ContentTypesFacet : CollectionFacet<ContentType>
{
	public ContentTypesFacet()
	{
	}

	public ContentTypesFacet(IEnumerable<ContentType> initialItems)
	{
		((Collection<ContentType>)(object)this).AddRange(initialItems);
	}
}
