using System.Collections.Generic;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;

namespace Microsoft.SharePoint.WebTemplateExtensions.Model;

internal class SiteDesign
{
	internal IReadOnlyList<SiteScript> scripts;

	internal SiteDesignMetadata metadata;

	internal SiteDesign(IReadOnlyList<SiteScript> recipes, SiteDesignMetadata metadata)
	{
		scripts = recipes;
		this.metadata = metadata;
	}
}
