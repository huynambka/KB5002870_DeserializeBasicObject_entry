using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200310F RID: 12559
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.30.0")]
	internal class UpdateTVF_Sites_IdGT : SPContentDatabaseAction
	{
		// Token: 0x17009BDC RID: 39900
		// (get) Token: 0x0601E4D0 RID: 124112 RVA: 0x00A7922A File Offset: 0x00A7742A
		public override string Description
		{
			get
			{
				return "Update TVF_Sites_IdGT";
			}
		}

		// Token: 0x17009BDD RID: 39901
		// (get) Token: 0x0601E4D1 RID: 124113 RVA: 0x00A79231 File Offset: 0x00A77431
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.UpdateTVF_Sites_IdGT();
			}
		}
	}
}
