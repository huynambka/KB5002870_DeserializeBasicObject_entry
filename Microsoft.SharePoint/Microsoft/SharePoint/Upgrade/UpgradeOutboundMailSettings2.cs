using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200329D RID: 12957
	[TargetSchemaVersion("16.0.16.0")]
	internal class UpgradeOutboundMailSettings2 : SPWebApplicationAction
	{
		// Token: 0x17009E2E RID: 40494
		// (get) Token: 0x0601EA03 RID: 125443 RVA: 0x00A88DD1 File Offset: 0x00A86FD1
		public override string Description
		{
			get
			{
				return "Updates outbound mail settings on the SPWebApplication.";
			}
		}

		// Token: 0x0601EA04 RID: 125444 RVA: 0x00A88DD8 File Offset: 0x00A86FD8
		public override void Upgrade()
		{
		}
	}
}
