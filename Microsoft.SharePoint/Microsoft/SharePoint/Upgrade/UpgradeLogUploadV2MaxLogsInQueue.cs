using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032AE RID: 12974
	[TargetSchemaVersion("16.0.33.0")]
	internal class UpgradeLogUploadV2MaxLogsInQueue : SPWebApplicationAction
	{
		// Token: 0x17009E3F RID: 40511
		// (get) Token: 0x0601EA36 RID: 125494 RVA: 0x00A890E4 File Offset: 0x00A872E4
		public override string Description
		{
			get
			{
				return "Updates sync client policy settings for LogUploadV2MaxLogsInQueue.";
			}
		}

		// Token: 0x0601EA37 RID: 125495 RVA: 0x00A890EB File Offset: 0x00A872EB
		public override void Upgrade()
		{
		}
	}
}
