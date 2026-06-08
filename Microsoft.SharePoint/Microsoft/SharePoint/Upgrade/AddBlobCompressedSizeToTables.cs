using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031A6 RID: 12710
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.144.0")]
	internal class AddBlobCompressedSizeToTables : SPContentDatabaseAction
	{
		// Token: 0x17009D05 RID: 40197
		// (get) Token: 0x0601E695 RID: 124565 RVA: 0x00A7A052 File Offset: 0x00A78252
		public override string Description
		{
			get
			{
				return "Add a compressed blob size column to deleted abs, docstream, and dead abs blobs tables.";
			}
		}

		// Token: 0x17009D06 RID: 40198
		// (get) Token: 0x0601E696 RID: 124566 RVA: 0x00A7A059 File Offset: 0x00A78259
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddBlobCompressedSizeToTables();
			}
		}
	}
}
