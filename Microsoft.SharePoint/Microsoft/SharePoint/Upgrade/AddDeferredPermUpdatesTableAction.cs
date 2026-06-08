using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003131 RID: 12593
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.69.0")]
	internal class AddDeferredPermUpdatesTableAction : SPContentDatabaseAction
	{
		// Token: 0x17009C1C RID: 39964
		// (get) Token: 0x0601E536 RID: 124214 RVA: 0x00A79628 File Offset: 0x00A77828
		public override string Description
		{
			get
			{
				return "Creates the DeferredPermUpdates table.";
			}
		}

		// Token: 0x17009C1D RID: 39965
		// (get) Token: 0x0601E537 RID: 124215 RVA: 0x00A7962F File Offset: 0x00A7782F
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDeferredPermUpdatesTable();
			}
		}
	}
}
