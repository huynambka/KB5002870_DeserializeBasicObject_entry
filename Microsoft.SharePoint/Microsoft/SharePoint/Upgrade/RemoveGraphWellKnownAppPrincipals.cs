using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003264 RID: 12900
	[TargetSchemaVersion("16.0.1.0")]
	internal class RemoveGraphWellKnownAppPrincipals : SPWebServiceAction
	{
		// Token: 0x17009DFA RID: 40442
		// (get) Token: 0x0601E95B RID: 125275 RVA: 0x00A877B4 File Offset: 0x00A859B4
		public override string Description
		{
			get
			{
				return "Remove graph well known app principal.";
			}
		}

		// Token: 0x0601E95C RID: 125276 RVA: 0x00A877BC File Offset: 0x00A859BC
		public override void Upgrade()
		{
			SPWebService webService = base.WebService;
			if (SPFarm.Local.InitializationSettings.GetValueOrDefault<bool>("AllowCreateWellKnownPrincipals", false) && webService.Id == SPWebService.ContentService.Id)
			{
				SPWellKnownAppPrincipal spwellKnownAppPrincipal = null;
				if (SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal("00000003-0000-0000-c000-000000000000", out spwellKnownAppPrincipal))
				{
					spwellKnownAppPrincipal.Delete();
				}
			}
		}
	}
}
