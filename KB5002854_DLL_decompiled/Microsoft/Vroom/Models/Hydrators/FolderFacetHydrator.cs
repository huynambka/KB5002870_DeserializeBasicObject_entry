using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPListItem, FolderFacet>))]
[SingletonLifetime]
internal class FolderFacetHydrator : IModelHydrator<ISPListItem, FolderFacet>
{
	public bool CanHydrateFrom(ISPListItem data)
	{
		return data?.IsFolder ?? false;
	}

	public void Hydrate(FolderFacet model, ISPListItem item, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)model, "model");
		ObjectExtensions.ThrowIfArgumentNull((object)item, "data");
		model.ChildCount = item.ChildCount;
	}
}
