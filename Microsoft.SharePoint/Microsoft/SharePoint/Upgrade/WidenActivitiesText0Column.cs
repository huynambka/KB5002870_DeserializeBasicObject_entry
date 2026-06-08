using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003194 RID: 12692
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.127.0")]
	internal class WidenActivitiesText0Column : SPContentDatabaseAction
	{
		// Token: 0x17009CE1 RID: 40161
		// (get) Token: 0x0601E65F RID: 124511 RVA: 0x00A79EC6 File Offset: 0x00A780C6
		public override string Description
		{
			get
			{
				return "Widen Activities Text0 to 400.";
			}
		}

		// Token: 0x17009CE2 RID: 40162
		// (get) Token: 0x0601E660 RID: 124512 RVA: 0x00A79ECD File Offset: 0x00A780CD
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenActivitiesText0Column();
			}
		}
	}
}
