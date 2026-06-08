using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200326A RID: 12906
	[TargetSchemaVersion("16.0.7.0")]
	internal class UpdateAllAlertTemplates : SPWebServiceAction
	{
		// Token: 0x17009E00 RID: 40448
		// (get) Token: 0x0601E96D RID: 125293 RVA: 0x00A87998 File Offset: 0x00A85B98
		public override string Description
		{
			get
			{
				return "UpdateAllAlertTemplates:: overiden by version 16.0.9.0 - AlertTemplatesUpdate";
			}
		}

		// Token: 0x0601E96E RID: 125294 RVA: 0x00A8799F File Offset: 0x00A85B9F
		public override void Upgrade()
		{
		}
	}
}
