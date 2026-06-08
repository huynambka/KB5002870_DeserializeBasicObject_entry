using System;
using Microsoft.SharePoint.WebTemplateExtensions.Model;

namespace Microsoft.SharePoint.WebTemplateExtensions
{
	// Token: 0x020038FA RID: 14586
	internal interface ISiteScriptManager
	{
		// Token: 0x06021C4A RID: 138314
		SiteDesign LoadSiteDesign(SiteDesignMetadataLoader siteDesignMetadataLoader, ActionRegistry actionRegistry);
	}
}
