using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003263 RID: 12899
	[TargetSchemaVersion("15.0.5.0")]
	internal class UpdateWellKnownAppPrincipals : SPWebServiceAction
	{
		// Token: 0x17009DF9 RID: 40441
		// (get) Token: 0x0601E958 RID: 125272 RVA: 0x00A8771F File Offset: 0x00A8591F
		public override string Description
		{
			get
			{
				return "Update Well Known App Principals in the farm.";
			}
		}

		// Token: 0x0601E959 RID: 125273 RVA: 0x00A87728 File Offset: 0x00A85928
		public override void Upgrade()
		{
			SPWebService webService = base.WebService;
			if (webService.Id == SPWebService.ContentService.Id && SPFarm.Local.InitializationSettings.GetValueOrDefault<bool>("AllowCreateWellKnownPrincipals", false))
			{
				SPWellKnownAppPrincipal spwellKnownAppPrincipal = null;
				if (SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("00000007-0000-0000-c000-000000000000", out spwellKnownAppPrincipal))
				{
					spwellKnownAppPrincipal.PermissionXml = "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>";
					spwellKnownAppPrincipal.Update();
				}
				SPWellKnownAppPrincipal spwellKnownAppPrincipal2 = null;
				if (!SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("00000002-0000-0ff1-ce00-000000000000", out spwellKnownAppPrincipal2))
				{
					SPWellKnownAppPrincipal.Create("00000002-0000-0ff1-ce00-000000000000", "<AppPermissionRequests AllowAppOnlyPolicy=\"true\"><AppPermissionRequest Scope=\"http://sharepoint/content/tenant\" Right=\"FullControl\" /><AppPermissionRequest Scope=\"http://sharepoint/social/tenant\" Right=\"Read\" /></AppPermissionRequests>", webService);
				}
			}
		}
	}
}
