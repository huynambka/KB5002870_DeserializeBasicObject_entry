using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPListItem, PackageFacet>))]
internal class PackageFacetHydrator : IModelHydrator<ISPListItem, PackageFacet>
{
	public bool CanHydrateFrom(ISPListItem listItem)
	{
		if (listItem != null)
		{
			return listItem.ProgId == "OneNote.Notebook";
		}
		return false;
	}

	public void Hydrate(PackageFacet model, ISPListItem listItem, ODataQueryOptions queryOptions)
	{
		model.Type = "oneNote";
	}
}
