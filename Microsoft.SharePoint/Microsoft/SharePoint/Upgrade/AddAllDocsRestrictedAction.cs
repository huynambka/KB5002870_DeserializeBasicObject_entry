using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200312C RID: 12588
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.64.0")]
	internal class AddAllDocsRestrictedAction : SPContentDatabaseAction
	{
		// Token: 0x17009C12 RID: 39954
		// (get) Token: 0x0601E527 RID: 124199 RVA: 0x00A795BA File Offset: 0x00A777BA
		public override string Description
		{
			get
			{
				return "Add Restricted column to AllDocs table.";
			}
		}

		// Token: 0x17009C13 RID: 39955
		// (get) Token: 0x0601E528 RID: 124200 RVA: 0x00A795C1 File Offset: 0x00A777C1
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddAllDocsRestrictedColumn();
			}
		}
	}
}
