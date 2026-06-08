using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003268 RID: 12904
	[TargetSchemaVersion("16.0.5.0")]
	internal class UpdateCrmKnownAppPrincipals : SPWebServiceAction
	{
		// Token: 0x17009DFE RID: 40446
		// (get) Token: 0x0601E967 RID: 125287 RVA: 0x00A87914 File Offset: 0x00A85B14
		public override string Description
		{
			get
			{
				return "Update Crm Well Known App Principals in the farm.";
			}
		}

		// Token: 0x0601E968 RID: 125288 RVA: 0x00A8791C File Offset: 0x00A85B1C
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
			}
		}
	}
}
