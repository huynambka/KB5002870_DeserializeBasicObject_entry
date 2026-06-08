using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003150 RID: 12624
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.100.0")]
	internal class AddLockHintsForWnsAction : SPContentDatabaseAction
	{
		// Token: 0x17009C5A RID: 40026
		// (get) Token: 0x0601E593 RID: 124307 RVA: 0x00A798D3 File Offset: 0x00A77AD3
		public override string Description
		{
			get
			{
				return "Add lock hints for WNS.";
			}
		}

		// Token: 0x17009C5B RID: 40027
		// (get) Token: 0x0601E594 RID: 124308 RVA: 0x00A798DA File Offset: 0x00A77ADA
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddLockHintsForWns();
			}
		}
	}
}
