using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200321B RID: 12827
	[TargetSchemaVersion("16.0.12.0", FromBuild = "16.0.0.0", ToBuild = "17.0.0.0")]
	internal class AddOwinWebApiAssemblyBindingRedirect : SPWebConfigIisSiteAction
	{
		// Token: 0x17009DA6 RID: 40358
		// (get) Token: 0x0601E856 RID: 125014 RVA: 0x00A82E94 File Offset: 0x00A81094
		public override string Description
		{
			get
			{
				return "Stub action";
			}
		}

		// Token: 0x0601E857 RID: 125015 RVA: 0x00A82E9C File Offset: 0x00A8109C
		public override void Upgrade()
		{
			base.Log.InfoTag(20448725U, this.Description + " {0}", new object[] { base.AppWebConfigPath });
		}
	}
}
