using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.SiteProvisioning;

[Guid("C3DDD307-92C1-4109-B6B0-C49DD9D62931")]
internal sealed class SiteMasterProvisioningManager : Microsoft.Office.Server.SiteProvisioning.BaseSiteProvisioningManager
{
	internal SiteMasterProvisioningManager(string webTemplate, int lcid, int compatibilityLevel, SPContentDatabase contentDatabase, Uri rootSiteUri)
	{
	}

	internal SiteMasterProvisioningManager(Microsoft.Office.Server.SiteProvisioning.SiteMasterProvisioningContext provCtx)
	{
	}

	internal override void CreateSite()
	{
	}

	internal void EnqueueWorkItem()
	{
	}
}
