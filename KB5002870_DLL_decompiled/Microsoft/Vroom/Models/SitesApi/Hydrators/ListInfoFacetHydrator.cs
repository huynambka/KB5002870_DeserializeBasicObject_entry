using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Models.SitesApi.Facets;
using Microsoft.Vroom.Wrappers;
using OneDrive.DotNetUtilities.Extensions;

namespace Microsoft.Vroom.Models.SitesApi.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPList, ListInfoFacet>))]
internal class ListInfoFacetHydrator : IModelHydrator<ISPList, ListInfoFacet>
{
	public bool CanHydrateFrom(ISPList list)
	{
		return list != null;
	}

	public void Hydrate(ListInfoFacet model, ISPList list, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)model, "model");
		ObjectExtensions.ThrowIfArgumentNull((object)list, "list");
		model.ContentTypesEnabled = list.ContentTypesEnabled;
		model.Hidden = list.Hidden;
		model.Template = StringExtensions.ToLowerCamelCase(list.BaseTemplate);
	}
}
