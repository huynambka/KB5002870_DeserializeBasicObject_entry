using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003216 RID: 12822
	[TargetSchemaVersion("16.0.7.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class EnableIisThrottleModule : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DA1 RID: 40353
		// (get) Token: 0x0601E844 RID: 124996 RVA: 0x00A82A29 File Offset: 0x00A80C29
		public override string Description
		{
			get
			{
				return "No-op Action";
			}
		}

		// Token: 0x0601E845 RID: 124997 RVA: 0x00A82A30 File Offset: 0x00A80C30
		public override void Upgrade()
		{
		}
	}
}
