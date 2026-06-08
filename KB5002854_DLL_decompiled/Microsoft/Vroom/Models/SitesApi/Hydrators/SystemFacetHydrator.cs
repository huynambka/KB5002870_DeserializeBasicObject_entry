using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.SitesApi.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPList, SystemFacet>))]
internal class SystemFacetHydrator : IModelHydrator<ISPList, SystemFacet>
{
	public bool CanHydrateFrom(ISPList list)
	{
		return list?.IsSystemList ?? false;
	}

	public void Hydrate(SystemFacet model, ISPList list, ODataQueryOptions queryOptions)
	{
	}
}
