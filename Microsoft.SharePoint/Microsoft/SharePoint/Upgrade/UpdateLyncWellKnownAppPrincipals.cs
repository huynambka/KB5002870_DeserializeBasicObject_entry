using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003265 RID: 12901
	[TargetSchemaVersion("16.0.2.0")]
	internal class UpdateLyncWellKnownAppPrincipals : SPWebServiceAction
	{
		// Token: 0x17009DFB RID: 40443
		// (get) Token: 0x0601E95E RID: 125278 RVA: 0x00A8781C File Offset: 0x00A85A1C
		public override string Description
		{
			get
			{
				return "Update Lync Well Known App Principals in the farm.";
			}
		}

		// Token: 0x0601E95F RID: 125279 RVA: 0x00A87824 File Offset: 0x00A85A24
		public override void Upgrade()
		{
			SPWebService webService = base.WebService;
			if (webService.Id == SPWebService.ContentService.Id && SPFarm.Local.InitializationSettings.GetValueOrDefault<bool>("AllowCreateWellKnownPrincipals", false))
			{
				SPWellKnownAppPrincipal spwellKnownAppPrincipal = null;
				if (!SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("00000004-0000-0ff1-ce00-000000000000", out spwellKnownAppPrincipal))
				{
					SPWellKnownAppPrincipal.Create("00000004-0000-0ff1-ce00-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>", webService);
				}
			}
		}
	}
}
