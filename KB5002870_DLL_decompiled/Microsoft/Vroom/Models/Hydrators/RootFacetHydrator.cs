using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPListItem, RootFacet>))]
[SingletonLifetime]
internal class RootFacetHydrator : IModelHydrator<ISPListItem, RootFacet>
{
	public bool CanHydrateFrom(ISPListItem data)
	{
		return data.ParentList.RootFolderUniqueId == data.UniqueId;
	}

	public void Hydrate(RootFacet model, ISPListItem data, ODataQueryOptions queryOptions)
	{
	}
}
