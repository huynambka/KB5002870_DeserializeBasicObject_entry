using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPListItem, MetaInfoFacet>))]
internal class MetaInfoFacetHydrator : IModelHydrator<ISPListItem, MetaInfoFacet>
{
	public bool CanHydrateFrom(ISPListItem item)
	{
		return item != null;
	}

	public void Hydrate(MetaInfoFacet facet, ISPListItem item, ODataQueryOptions queryOptions)
	{
		facet.MetaInfo = item.GetValueAsString("MetaInfo", shouldThrowIfMissing: false);
	}
}
