using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003155 RID: 12629
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.105.0")]
	internal class AddUserModifiedColumnToAllListsAux : SPContentDatabaseAction
	{
		// Token: 0x17009C63 RID: 40035
		// (get) Token: 0x0601E5A2 RID: 124322 RVA: 0x00A7995C File Offset: 0x00A77B5C
		public override string Description
		{
			get
			{
				return "Add UserModified timestamp column";
			}
		}

		// Token: 0x17009C64 RID: 40036
		// (get) Token: 0x0601E5A3 RID: 124323 RVA: 0x00A79963 File Offset: 0x00A77B63
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddUserModifiedColumnToAllListsAux();
			}
		}
	}
}
