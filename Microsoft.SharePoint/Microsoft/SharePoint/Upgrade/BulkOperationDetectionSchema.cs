using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031A8 RID: 12712
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.147.0")]
	internal class BulkOperationDetectionSchema : SPContentDatabaseAction
	{
		// Token: 0x17009D09 RID: 40201
		// (get) Token: 0x0601E69B RID: 124571 RVA: 0x00A7A07E File Offset: 0x00A7827E
		public override string Description
		{
			get
			{
				return "Add a TVF";
			}
		}

		// Token: 0x17009D0A RID: 40202
		// (get) Token: 0x0601E69C RID: 124572 RVA: 0x00A7A085 File Offset: 0x00A78285
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.BulkOperationDetectionSchema();
			}
		}
	}
}
