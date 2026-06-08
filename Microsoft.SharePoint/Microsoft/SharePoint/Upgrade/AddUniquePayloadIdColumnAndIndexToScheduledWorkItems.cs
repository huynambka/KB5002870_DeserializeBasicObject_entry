using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200318B RID: 12683
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.120.0")]
	internal class AddUniquePayloadIdColumnAndIndexToScheduledWorkItems : SPContentDatabaseAction
	{
		// Token: 0x17009CCF RID: 40143
		// (get) Token: 0x0601E644 RID: 124484 RVA: 0x00A79E00 File Offset: 0x00A78000
		public override string Description
		{
			get
			{
				return "Add UniquePayloadId Column and Index to ScheduledWorkItems table.";
			}
		}

		// Token: 0x17009CD0 RID: 40144
		// (get) Token: 0x0601E645 RID: 124485 RVA: 0x00A79E07 File Offset: 0x00A78007
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddUniquePayloadIdColumnAndIndexToScheduledWorkItems();
			}
		}
	}
}
