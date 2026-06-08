using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003176 RID: 12662
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.26")]
	internal class WidenEventCacheItemFullUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009CA5 RID: 40101
		// (get) Token: 0x0601E605 RID: 124421 RVA: 0x00A79C32 File Offset: 0x00A77E32
		public override string Description
		{
			get
			{
				return "Widen EventCache ItemFullUrl to support 400 characters.";
			}
		}

		// Token: 0x17009CA6 RID: 40102
		// (get) Token: 0x0601E606 RID: 124422 RVA: 0x00A79C39 File Offset: 0x00A77E39
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenEventCacheItemFullUrl400();
			}
		}
	}
}
