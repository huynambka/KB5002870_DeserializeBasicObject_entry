using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032A1 RID: 12961
	[TargetSchemaVersion("16.0.20.0")]
	internal class UpgradeMaxClientMBTransferredPerDay : SPWebApplicationAction
	{
		// Token: 0x17009E32 RID: 40498
		// (get) Token: 0x0601EA0F RID: 125455 RVA: 0x00A88EB4 File Offset: 0x00A870B4
		public override string Description
		{
			get
			{
				return "Updates sync client policy settings.";
			}
		}

		// Token: 0x0601EA10 RID: 125456 RVA: 0x00A88EBB File Offset: 0x00A870BB
		public override void Upgrade()
		{
		}
	}
}
