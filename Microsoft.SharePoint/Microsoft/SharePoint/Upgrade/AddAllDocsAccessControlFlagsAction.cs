using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200315A RID: 12634
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.110.0")]
	internal class AddAllDocsAccessControlFlagsAction : SPContentDatabaseAction
	{
		// Token: 0x17009C6D RID: 40045
		// (get) Token: 0x0601E5B1 RID: 124337 RVA: 0x00A799CA File Offset: 0x00A77BCA
		public override string Description
		{
			get
			{
				return "Add AccessControlFlags column to AllDocs table.";
			}
		}

		// Token: 0x17009C6E RID: 40046
		// (get) Token: 0x0601E5B2 RID: 124338 RVA: 0x00A799D1 File Offset: 0x00A77BD1
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddAllDocsAccessControlFlagsColumn();
			}
		}
	}
}
