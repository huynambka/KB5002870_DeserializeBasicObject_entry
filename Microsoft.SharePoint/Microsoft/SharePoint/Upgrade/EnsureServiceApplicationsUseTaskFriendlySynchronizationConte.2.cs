using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031D3 RID: 12755
	[TargetSchemaVersion("16.0.14.0")]
	internal sealed class EnsureServiceApplicationsUseTaskFriendlySynchronizationContextNoOp2 : SPFarmAction
	{
		// Token: 0x17009D49 RID: 40265
		// (get) Token: 0x0601E732 RID: 124722 RVA: 0x00A7CD36 File Offset: 0x00A7AF36
		public override string Description
		{
			get
			{
				return "No-op action.";
			}
		}

		// Token: 0x0601E733 RID: 124723 RVA: 0x00A7CD3D File Offset: 0x00A7AF3D
		public override void Upgrade()
		{
		}
	}
}
