using System;
using Microsoft.SharePoint.Alerts;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003273 RID: 12915
	[TargetSchemaVersion("16.0.19.0")]
	internal class AddNewMicroserviceDigestAlertTemplate : SPWebServiceAction
	{
		// Token: 0x17009E09 RID: 40457
		// (get) Token: 0x0601E988 RID: 125320 RVA: 0x00A87C70 File Offset: 0x00A85E70
		public override string Description
		{
			get
			{
				return "Insert new Digest Alert Template for Microservice.";
			}
		}

		// Token: 0x0601E989 RID: 125321 RVA: 0x00A87C77 File Offset: 0x00A85E77
		public override void Upgrade()
		{
			SPDigestAlertHandler.InsertMicroserviceDigestAlertTemplate(base.WebService);
		}
	}
}
