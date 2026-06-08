using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003153 RID: 12627
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.103.0")]
	internal class AddLockHintsForProcessStorageMetricsChangesV4 : SPContentDatabaseAction
	{
		// Token: 0x17009C5F RID: 40031
		// (get) Token: 0x0601E59C RID: 124316 RVA: 0x00A79930 File Offset: 0x00A77B30
		public override string Description
		{
			get
			{
				return "Add lock hints for process storage metrics V4.";
			}
		}

		// Token: 0x17009C60 RID: 40032
		// (get) Token: 0x0601E59D RID: 124317 RVA: 0x00A79937 File Offset: 0x00A77B37
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddLockHintsForProcessStorageMetricsChangesV4();
			}
		}
	}
}
