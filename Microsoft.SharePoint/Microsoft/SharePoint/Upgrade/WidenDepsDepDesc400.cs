using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003174 RID: 12660
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.24")]
	internal class WidenDepsDepDesc400 : SPContentDatabaseAction
	{
		// Token: 0x17009CA1 RID: 40097
		// (get) Token: 0x0601E5FF RID: 124415 RVA: 0x00A79C06 File Offset: 0x00A77E06
		public override string Description
		{
			get
			{
				return "Widen Deps DepDesc to support 400 characters.";
			}
		}

		// Token: 0x17009CA2 RID: 40098
		// (get) Token: 0x0601E600 RID: 124416 RVA: 0x00A79C0D File Offset: 0x00A77E0D
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenDepsDepDesc400();
			}
		}
	}
}
