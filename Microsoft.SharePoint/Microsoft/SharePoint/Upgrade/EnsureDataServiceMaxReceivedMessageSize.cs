using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200325E RID: 12894
	[TargetSchemaVersion("4.0.6.0")]
	internal class EnsureDataServiceMaxReceivedMessageSize : SPWebServiceAction
	{
		// Token: 0x17009DF4 RID: 40436
		// (get) Token: 0x0601E949 RID: 125257 RVA: 0x00A875C4 File Offset: 0x00A857C4
		public override string Description
		{
			get
			{
				return "Ensure MaxReceivedMessageSize for Astoria service is configured.";
			}
		}

		// Token: 0x0601E94A RID: 125258 RVA: 0x00A875CC File Offset: 0x00A857CC
		public override void Upgrade()
		{
			SPWcfServiceSettings spwcfServiceSettings = new SPWcfServiceSettings();
			spwcfServiceSettings.MaxReceivedMessageSize = 10485760;
			base.WebService.WcfServiceSettings["listdata.svc"] = spwcfServiceSettings;
			base.WebService.Update();
		}
	}
}
