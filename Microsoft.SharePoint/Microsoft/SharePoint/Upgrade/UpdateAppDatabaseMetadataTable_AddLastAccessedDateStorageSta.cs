using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003107 RID: 12551
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.22.0")]
	internal class UpdateAppDatabaseMetadataTable_AddLastAccessedDateStorageStateCols : SPContentDatabaseAction
	{
		// Token: 0x17009BCD RID: 39885
		// (get) Token: 0x0601E4B8 RID: 124088 RVA: 0x00A78C25 File Offset: 0x00A76E25
		public override string Description
		{
			get
			{
				return "Add LastAccessedDate and StorageState columns to AppDatabaseMetadata table.";
			}
		}

		// Token: 0x17009BCE RID: 39886
		// (get) Token: 0x0601E4B9 RID: 124089 RVA: 0x00A78C2C File Offset: 0x00A76E2C
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddLastAccessedDateStorageStateCols();
			}
		}
	}
}
