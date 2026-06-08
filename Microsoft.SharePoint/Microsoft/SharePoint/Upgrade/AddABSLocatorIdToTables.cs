using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200314B RID: 12619
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.95.0")]
	internal class AddABSLocatorIdToTables : SPContentDatabaseAction
	{
		// Token: 0x17009C50 RID: 40016
		// (get) Token: 0x0601E584 RID: 124292 RVA: 0x00A79865 File Offset: 0x00A77A65
		public override string Description
		{
			get
			{
				return "Add the ABSLocatorId to the DocStreams and DeletedAbsBlob Table.";
			}
		}

		// Token: 0x17009C51 RID: 40017
		// (get) Token: 0x0601E585 RID: 124293 RVA: 0x00A7986C File Offset: 0x00A77A6C
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddABSLoctorIdToTables();
			}
		}
	}
}
