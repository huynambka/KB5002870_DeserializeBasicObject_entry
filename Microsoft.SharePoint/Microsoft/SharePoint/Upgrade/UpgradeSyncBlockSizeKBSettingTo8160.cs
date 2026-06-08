using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003298 RID: 12952
	[TargetSchemaVersion("16.0.11.0")]
	internal class UpgradeSyncBlockSizeKBSettingTo8160 : SPWebApplicationAction
	{
		// Token: 0x17009E29 RID: 40489
		// (get) Token: 0x0601E9F4 RID: 125428 RVA: 0x00A88C04 File Offset: 0x00A86E04
		public override string Description
		{
			get
			{
				return "Sets Upload and Download BlockSizeKB to 8160.";
			}
		}

		// Token: 0x0601E9F5 RID: 125429 RVA: 0x00A88C0B File Offset: 0x00A86E0B
		public override void Upgrade()
		{
		}
	}
}
