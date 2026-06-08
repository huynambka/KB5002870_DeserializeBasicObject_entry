using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003197 RID: 12695
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.130.0")]
	internal class AddAbsStreamDataWithValidation : SPContentDatabaseAction
	{
		// Token: 0x17009CE7 RID: 40167
		// (get) Token: 0x0601E668 RID: 124520 RVA: 0x00A79F08 File Offset: 0x00A78108
		public override string Description
		{
			get
			{
				return "Add TVP to make it so blob drain validates before put.";
			}
		}

		// Token: 0x17009CE8 RID: 40168
		// (get) Token: 0x0601E669 RID: 124521 RVA: 0x00A79F0F File Offset: 0x00A7810F
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddAbsStreamDataWithValidation();
			}
		}
	}
}
