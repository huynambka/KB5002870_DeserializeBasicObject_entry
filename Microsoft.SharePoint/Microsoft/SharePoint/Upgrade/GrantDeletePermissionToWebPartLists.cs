using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003113 RID: 12563
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.35.0")]
	internal class GrantDeletePermissionToWebPartLists : SPContentDatabaseAction
	{
		// Token: 0x17009BE2 RID: 39906
		// (get) Token: 0x0601E4DC RID: 124124 RVA: 0x00A792E6 File Offset: 0x00A774E6
		public override string Description
		{
			get
			{
				return "Grant DELETE permission to SPDataAccess role on WebPartLists.";
			}
		}

		// Token: 0x0601E4DD RID: 124125 RVA: 0x00A792F0 File Offset: 0x00A774F0
		public override void Upgrade()
		{
			string text = "GRANT DELETE ON [dbo].[WebPartLists] TO [SPDataAccess]";
			base.ExecuteDataDefinitionMethod(this.SqlSession, text);
		}
	}
}
