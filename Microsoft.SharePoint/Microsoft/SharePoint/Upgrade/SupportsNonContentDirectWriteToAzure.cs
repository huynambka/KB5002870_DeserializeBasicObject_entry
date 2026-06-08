using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200312D RID: 12589
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.65.0")]
	internal class SupportsNonContentDirectWriteToAzure : SPContentDatabaseAction
	{
		// Token: 0x17009C14 RID: 39956
		// (get) Token: 0x0601E52A RID: 124202 RVA: 0x00A795D0 File Offset: 0x00A777D0
		public override string Description
		{
			get
			{
				return "Add TVP for non content direct write to ABS";
			}
		}

		// Token: 0x17009C15 RID: 39957
		// (get) Token: 0x0601E52B RID: 124203 RVA: 0x00A795D7 File Offset: 0x00A777D7
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDirectWriteToAzureStreamData();
			}
		}
	}
}
