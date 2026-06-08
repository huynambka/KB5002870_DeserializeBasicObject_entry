using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003226 RID: 12838
	[TargetSchemaVersion("16.0.23.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class EnableMultipleSiteBindings : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DB1 RID: 40369
		// (get) Token: 0x0601E882 RID: 125058 RVA: 0x00A83C3D File Offset: 0x00A81E3D
		public override string Description
		{
			get
			{
				return "No-op action.";
			}
		}

		// Token: 0x0601E883 RID: 125059 RVA: 0x00A83C44 File Offset: 0x00A81E44
		public override void Upgrade()
		{
		}
	}
}
