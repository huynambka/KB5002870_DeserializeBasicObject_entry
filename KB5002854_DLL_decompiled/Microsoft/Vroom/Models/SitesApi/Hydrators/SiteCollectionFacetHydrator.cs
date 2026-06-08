using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Models.SitesApi.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.SitesApi.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPSite, SiteCollectionFacet>))]
internal class SiteCollectionFacetHydrator : IModelHydrator<ISPSite, SiteCollectionFacet>
{
	public bool CanHydrateFrom(ISPSite site)
	{
		return site != null;
	}

	public void Hydrate(SiteCollectionFacet model, ISPSite site, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)model, "model");
		ObjectExtensions.ThrowIfArgumentNull((object)site, "site");
		model.HostName = site.HostName;
	}
}
