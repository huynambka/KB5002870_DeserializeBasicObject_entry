using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPListItem, MediaServiceFacet>))]
internal class MediaServiceFacetHydrator : IModelHydrator<ISPListItem, MediaServiceFacet>
{
	public bool CanHydrateFrom(ISPListItem item)
	{
		return item != null;
	}

	public void Hydrate(MediaServiceFacet facet, ISPListItem item, ODataQueryOptions queryOptions)
	{
		facet.Metadata = item.GetValueAsString("MediaServiceMetadata", shouldThrowIfMissing: false);
	}
}
