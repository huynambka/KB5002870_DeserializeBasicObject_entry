using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200326F RID: 12911
	[TargetSchemaVersion("16.0.13.0")]
	internal class UpdateOneNoteKnownAppPrincipals : SPWebServiceAction
	{
		// Token: 0x17009E05 RID: 40453
		// (get) Token: 0x0601E97C RID: 125308 RVA: 0x00A87B3B File Offset: 0x00A85D3B
		public override string Description
		{
			get
			{
				return "Update OneNote Well Known App Principals in the farm.";
			}
		}

		// Token: 0x0601E97D RID: 125309 RVA: 0x00A87B44 File Offset: 0x00A85D44
		public override void Upgrade()
		{
			SPWebService webService = base.WebService;
			if (webService.Id == SPWebService.ContentService.Id && SPFarm.Local.InitializationSettings.GetValueOrDefault<bool>("AllowCreateWellKnownPrincipals", false))
			{
				SPWellKnownAppPrincipal spwellKnownAppPrincipal = null;
				if (SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("2d4d3d8e-2be3-4bef-9f87-7875a61c29de", out spwellKnownAppPrincipal))
				{
					spwellKnownAppPrincipal.PermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/search\" Right=\"QueryAsUserIgnoreAppPrincipal\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>";
					spwellKnownAppPrincipal.Update();
				}
			}
		}
	}
}
