using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032AB RID: 12971
	[TargetSchemaVersion("16.0.30.0")]
	internal class UpgradeLogUploadV2MaxSecondsBetweenBatches : SPWebApplicationAction
	{
		// Token: 0x17009E3C RID: 40508
		// (get) Token: 0x0601EA2D RID: 125485 RVA: 0x00A890B1 File Offset: 0x00A872B1
		public override string Description
		{
			get
			{
				return "Updates sync client policy settings for LogUploadV2MaxSecondsBetweenBatches.";
			}
		}

		// Token: 0x0601EA2E RID: 125486 RVA: 0x00A890B8 File Offset: 0x00A872B8
		public override void Upgrade()
		{
		}
	}
}
