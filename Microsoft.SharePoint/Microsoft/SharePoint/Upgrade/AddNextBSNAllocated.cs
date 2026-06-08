using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200312B RID: 12587
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.63.0")]
	internal class AddNextBSNAllocated : SPContentDatabaseAction
	{
		// Token: 0x17009C10 RID: 39952
		// (get) Token: 0x0601E524 RID: 124196 RVA: 0x00A795A4 File Offset: 0x00A777A4
		public override string Description
		{
			get
			{
				return "AddNextBSNAllocated.";
			}
		}

		// Token: 0x17009C11 RID: 39953
		// (get) Token: 0x0601E525 RID: 124197 RVA: 0x00A795AB File Offset: 0x00A777AB
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddNextBSNAllocated();
			}
		}
	}
}
