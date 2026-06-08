using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200321F RID: 12831
	[TargetSchemaVersion("16.0.16.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class EnableUseTaskFriendlySynchronizationContextNoOp2 : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DAA RID: 40362
		// (get) Token: 0x0601E866 RID: 125030 RVA: 0x00A8349E File Offset: 0x00A8169E
		public override string Description
		{
			get
			{
				return "No-op Action";
			}
		}

		// Token: 0x0601E867 RID: 125031 RVA: 0x00A834A5 File Offset: 0x00A816A5
		public override void Upgrade()
		{
		}
	}
}
