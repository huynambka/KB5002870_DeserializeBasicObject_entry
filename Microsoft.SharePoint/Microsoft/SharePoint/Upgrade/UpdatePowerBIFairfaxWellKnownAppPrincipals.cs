using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003271 RID: 12913
	[TargetSchemaVersion("16.0.16.0")]
	internal class UpdatePowerBIFairfaxWellKnownAppPrincipals : SPWebServiceAction
	{
		// Token: 0x17009E07 RID: 40455
		// (get) Token: 0x0601E982 RID: 125314 RVA: 0x00A87BEB File Offset: 0x00A85DEB
		public override string Description
		{
			get
			{
				return "Update PowerBI Fairfax Well Known App Principals in the farm.";
			}
		}

		// Token: 0x0601E983 RID: 125315 RVA: 0x00A87BF4 File Offset: 0x00A85DF4
		public override void Upgrade()
		{
			SPWebService webService = base.WebService;
			if (webService.Id == SPWebService.ContentService.Id && SPFarm.Local.InitializationSettings.GetValueOrDefault<bool>("AllowCreateWellKnownPrincipals", false))
			{
				SPWellKnownAppPrincipal spwellKnownAppPrincipal = null;
				if (!SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("fc4979e5-0aa5-429f-b13a-5d1365be5566", out spwellKnownAppPrincipal))
				{
					SPWellKnownAppPrincipal.Create("fc4979e5-0aa5-429f-b13a-5d1365be5566", "<AppPermissionRequests AllowAppOnlyPolicy=\"false\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /></AppPermissionRequests>", webService);
				}
			}
		}
	}
}
