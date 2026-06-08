using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003192 RID: 12690
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.125.0")]
	internal class AddTVPForSiteKeyUpdate : SPContentDatabaseAction
	{
		// Token: 0x17009CDD RID: 40157
		// (get) Token: 0x0601E659 RID: 124505 RVA: 0x00A79E9A File Offset: 0x00A7809A
		public override string Description
		{
			get
			{
				return "Adds TVP for updating absinfos for site key change.";
			}
		}

		// Token: 0x17009CDE RID: 40158
		// (get) Token: 0x0601E65A RID: 124506 RVA: 0x00A79EA1 File Offset: 0x00A780A1
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVPForSiteKeyUpdate();
			}
		}
	}
}
