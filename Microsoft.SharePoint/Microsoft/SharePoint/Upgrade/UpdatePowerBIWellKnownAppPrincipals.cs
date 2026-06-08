using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003266 RID: 12902
	[TargetSchemaVersion("16.0.3.0")]
	internal class UpdatePowerBIWellKnownAppPrincipals : SPWebServiceAction
	{
		// Token: 0x17009DFC RID: 40444
		// (get) Token: 0x0601E961 RID: 125281 RVA: 0x00A8788F File Offset: 0x00A85A8F
		public override string Description
		{
			get
			{
				return "Update PowerBI Well Known App Principals in the farm.";
			}
		}

		// Token: 0x0601E962 RID: 125282 RVA: 0x00A87898 File Offset: 0x00A85A98
		public override void Upgrade()
		{
			SPWebService webService = base.WebService;
			if (webService.Id == SPWebService.ContentService.Id && SPFarm.Local.InitializationSettings.GetValueOrDefault<bool>("AllowCreateWellKnownPrincipals", false))
			{
				SPWellKnownAppPrincipal spwellKnownAppPrincipal = null;
				if (!SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("00000009-0000-0000-c000-000000000000", out spwellKnownAppPrincipal))
				{
					SPWellKnownAppPrincipal.Create("00000009-0000-0000-c000-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>", webService);
				}
			}
		}
	}
}
