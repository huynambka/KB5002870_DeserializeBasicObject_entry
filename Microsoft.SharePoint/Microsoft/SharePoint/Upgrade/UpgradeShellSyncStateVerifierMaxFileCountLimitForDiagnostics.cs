using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032AF RID: 12975
	[TargetSchemaVersion("16.0.34.0")]
	internal class UpgradeShellSyncStateVerifierMaxFileCountLimitForDiagnostics : SPWebApplicationAction
	{
		// Token: 0x17009E40 RID: 40512
		// (get) Token: 0x0601EA39 RID: 125497 RVA: 0x00A890F5 File Offset: 0x00A872F5
		public override string Description
		{
			get
			{
				return "Updates sync client policy settings for ShellSyncStateVerifierMaxFileCountLimitForDiagnostics.";
			}
		}

		// Token: 0x0601EA3A RID: 125498 RVA: 0x00A890FC File Offset: 0x00A872FC
		public override void Upgrade()
		{
		}
	}
}
