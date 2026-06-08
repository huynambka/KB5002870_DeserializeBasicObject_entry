using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003175 RID: 12661
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.25")]
	internal class WidenDepsFullUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009CA3 RID: 40099
		// (get) Token: 0x0601E602 RID: 124418 RVA: 0x00A79C1C File Offset: 0x00A77E1C
		public override string Description
		{
			get
			{
				return "Widen Deps FullUrl to support 400 characters.";
			}
		}

		// Token: 0x17009CA4 RID: 40100
		// (get) Token: 0x0601E603 RID: 124419 RVA: 0x00A79C23 File Offset: 0x00A77E23
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenDepsFullUrl400();
			}
		}
	}
}
