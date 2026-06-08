using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032A6 RID: 12966
	[TargetSchemaVersion("16.0.25.0")]
	internal class UpgradeDownloadStreamingMaxSizeKB : SPWebApplicationAction
	{
		// Token: 0x17009E37 RID: 40503
		// (get) Token: 0x0601EA1E RID: 125470 RVA: 0x00A88FB5 File Offset: 0x00A871B5
		public override string Description
		{
			get
			{
				return "Updates sync client policy settings.";
			}
		}

		// Token: 0x0601EA1F RID: 125471 RVA: 0x00A88FBC File Offset: 0x00A871BC
		public override void Upgrade()
		{
		}
	}
}
