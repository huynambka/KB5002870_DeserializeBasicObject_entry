using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003215 RID: 12821
	[TargetSchemaVersion("16.0.6.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class EnableUseTaskFriendlySynchronizationContextNoOp : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DA0 RID: 40352
		// (get) Token: 0x0601E841 RID: 124993 RVA: 0x00A82A18 File Offset: 0x00A80C18
		public override string Description
		{
			get
			{
				return "No-op Action";
			}
		}

		// Token: 0x0601E842 RID: 124994 RVA: 0x00A82A1F File Offset: 0x00A80C1F
		public override void Upgrade()
		{
		}
	}
}
