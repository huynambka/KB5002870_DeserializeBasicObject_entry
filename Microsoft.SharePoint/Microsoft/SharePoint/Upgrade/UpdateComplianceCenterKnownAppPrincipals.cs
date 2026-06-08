using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200326E RID: 12910
	[TargetSchemaVersion("16.0.11.0")]
	internal class UpdateComplianceCenterKnownAppPrincipals : SPWebServiceAction
	{
		// Token: 0x17009E04 RID: 40452
		// (get) Token: 0x0601E979 RID: 125305 RVA: 0x00A87AC9 File Offset: 0x00A85CC9
		public override string Description
		{
			get
			{
				return "Update ComplianceCenter Well Known App Principals in the farm.";
			}
		}

		// Token: 0x0601E97A RID: 125306 RVA: 0x00A87AD0 File Offset: 0x00A85CD0
		public override void Upgrade()
		{
			SPWebService webService = base.WebService;
			if (webService.Id == SPWebService.ContentService.Id && SPFarm.Local.InitializationSettings.GetValueOrDefault<bool>("AllowCreateWellKnownPrincipals", false))
			{
				SPWellKnownAppPrincipal spwellKnownAppPrincipal = null;
				if (SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("80ccca67-54bd-44ab-8625-4b79c4dc7775", out spwellKnownAppPrincipal))
				{
					spwellKnownAppPrincipal.PermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/taxonomy\" Right=\"Read\" /></AppPermissionRequests>";
					spwellKnownAppPrincipal.Update();
				}
			}
		}
	}
}
