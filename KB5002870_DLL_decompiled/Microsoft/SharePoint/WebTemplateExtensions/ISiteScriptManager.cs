using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions;

internal interface ISiteScriptManager
{
	SiteDesign LoadSiteDesign(SiteDesignMetadataLoader siteDesignMetadataLoader, ActionRegistry actionRegistry);
}
