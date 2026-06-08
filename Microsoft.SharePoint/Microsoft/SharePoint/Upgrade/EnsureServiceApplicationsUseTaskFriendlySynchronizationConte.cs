using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031CC RID: 12748
	[TargetSchemaVersion("16.0.6.0")]
	internal sealed class EnsureServiceApplicationsUseTaskFriendlySynchronizationContextNoOp : SPFarmAction
	{
		// Token: 0x17009D3C RID: 40252
		// (get) Token: 0x0601E71A RID: 124698 RVA: 0x00A7CAB8 File Offset: 0x00A7ACB8
		public override string Description
		{
			get
			{
				return "No-op action.";
			}
		}

		// Token: 0x0601E71B RID: 124699 RVA: 0x00A7CABF File Offset: 0x00A7ACBF
		public override void Upgrade()
		{
		}
	}
}
