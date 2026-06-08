using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003297 RID: 12951
	[TargetSchemaVersion("16.0.10.0")]
	internal class UpgradeSyncBlockSizeKBSetting : SPWebApplicationAction
	{
		// Token: 0x17009E28 RID: 40488
		// (get) Token: 0x0601E9F1 RID: 125425 RVA: 0x00A88BF3 File Offset: 0x00A86DF3
		public override string Description
		{
			get
			{
				return "Sets Upload and Download BlockSizeKB to 4080.";
			}
		}

		// Token: 0x0601E9F2 RID: 125426 RVA: 0x00A88BFA File Offset: 0x00A86DFA
		public override void Upgrade()
		{
		}
	}
}
