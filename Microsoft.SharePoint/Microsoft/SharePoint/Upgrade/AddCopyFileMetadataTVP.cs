using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031A7 RID: 12711
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.146.0")]
	internal class AddCopyFileMetadataTVP : SPContentDatabaseAction
	{
		// Token: 0x17009D07 RID: 40199
		// (get) Token: 0x0601E698 RID: 124568 RVA: 0x00A7A068 File Offset: 0x00A78268
		public override string Description
		{
			get
			{
				return "Adds TVP to assist copying a file with multiple versions.";
			}
		}

		// Token: 0x17009D08 RID: 40200
		// (get) Token: 0x0601E699 RID: 124569 RVA: 0x00A7A06F File Offset: 0x00A7826F
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddCopyFileMetadataTVP();
			}
		}
	}
}
