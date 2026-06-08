using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003169 RID: 12649
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.13")]
	internal class WidenAllWebsCustomJSUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009C8B RID: 40075
		// (get) Token: 0x0601E5DE RID: 124382 RVA: 0x00A79B14 File Offset: 0x00A77D14
		public override string Description
		{
			get
			{
				return "Widen AllWebs CustomJSUrl to support 400 characters.";
			}
		}

		// Token: 0x17009C8C RID: 40076
		// (get) Token: 0x0601E5DF RID: 124383 RVA: 0x00A79B1B File Offset: 0x00A77D1B
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllWebsCustomJSUrl400();
			}
		}
	}
}
