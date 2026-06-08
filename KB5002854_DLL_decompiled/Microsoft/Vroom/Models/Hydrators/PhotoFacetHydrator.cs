using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPListItem, PhotoFacet>))]
[SingletonLifetime]
internal class PhotoFacetHydrator : IModelHydrator<ISPListItem, PhotoFacet>
{
	public bool CanHydrateFrom(ISPListItem data)
	{
		return data?.DatePictureTaken.HasValue ?? false;
	}

	public void Hydrate(PhotoFacet model, ISPListItem data, ODataQueryOptions queryOptions)
	{
		model.WhenTaken = data.DatePictureTaken;
	}
}
