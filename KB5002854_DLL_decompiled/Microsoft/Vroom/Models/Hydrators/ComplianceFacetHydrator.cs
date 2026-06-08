using System;
using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPListItem, ComplianceFacet>))]
internal class ComplianceFacetHydrator : IModelHydrator<ISPListItem, ComplianceFacet>
{
	public bool CanHydrateFrom(ISPListItem item)
	{
		return item != null;
	}

	public void Hydrate(ComplianceFacet facet, ISPListItem item, ODataQueryOptions queryOptions)
	{
		DateTime utcNow = DateTime.UtcNow;
		facet.TagWrittenTime = item.GetValueAsDateTime("_ComplianceTagWrittenTime", shouldThrowIfMissing: false);
		DateTimeOffset? tagWrittenTime = facet.TagWrittenTime;
		DateTimeOffset dateTimeOffset = utcNow;
		if (tagWrittenTime.HasValue && tagWrittenTime.GetValueOrDefault() >= dateTimeOffset && facet.TagWrittenTime <= DateTime.UtcNow)
		{
			facet.TagWrittenTime = null;
		}
	}
}
