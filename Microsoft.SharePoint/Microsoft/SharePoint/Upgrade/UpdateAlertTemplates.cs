using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003267 RID: 12903
	[TargetSchemaVersion("16.0.4.0")]
	internal class UpdateAlertTemplates : SPWebServiceAction
	{
		// Token: 0x17009DFD RID: 40445
		// (get) Token: 0x0601E964 RID: 125284 RVA: 0x00A87903 File Offset: 0x00A85B03
		public override string Description
		{
			get
			{
				return "UpdateAlertTemplates:: overiden by version 16.0.9.0 - AlertTemplatesUpdate";
			}
		}

		// Token: 0x0601E965 RID: 125285 RVA: 0x00A8790A File Offset: 0x00A85B0A
		public override void Upgrade()
		{
		}
	}
}
