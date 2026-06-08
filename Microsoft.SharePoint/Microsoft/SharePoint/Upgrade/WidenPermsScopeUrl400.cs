using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200317B RID: 12667
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.31")]
	internal class WidenPermsScopeUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009CAF RID: 40111
		// (get) Token: 0x0601E614 RID: 124436 RVA: 0x00A79CA0 File Offset: 0x00A77EA0
		public override string Description
		{
			get
			{
				return "Widen Perms ScopeUrl to support 400 characters.";
			}
		}

		// Token: 0x17009CB0 RID: 40112
		// (get) Token: 0x0601E615 RID: 124437 RVA: 0x00A79CA7 File Offset: 0x00A77EA7
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenPermsScopeUrl400();
			}
		}
	}
}
