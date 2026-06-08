using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031DA RID: 12762
	[TargetSchemaVersion("16.0.21.0")]
	internal sealed class EnsureServiceApplicationsUseTaskFriendlySynchronizationContextNoOp3 : SPFarmAction
	{
		// Token: 0x17009D52 RID: 40274
		// (get) Token: 0x0601E74B RID: 124747 RVA: 0x00A7D403 File Offset: 0x00A7B603
		public override string Description
		{
			get
			{
				return "No-op";
			}
		}

		// Token: 0x0601E74C RID: 124748 RVA: 0x00A7D40A File Offset: 0x00A7B60A
		public override void Upgrade()
		{
		}
	}
}
