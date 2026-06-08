using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200316E RID: 12654
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.18")]
	internal class WidenAuditDataDocLocation400 : SPContentDatabaseAction
	{
		// Token: 0x17009C95 RID: 40085
		// (get) Token: 0x0601E5ED RID: 124397 RVA: 0x00A79B82 File Offset: 0x00A77D82
		public override string Description
		{
			get
			{
				return "Widen AuditData DocLocation to support 400 characters.";
			}
		}

		// Token: 0x17009C96 RID: 40086
		// (get) Token: 0x0601E5EE RID: 124398 RVA: 0x00A79B89 File Offset: 0x00A77D89
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAuditDataDocLocation400();
			}
		}
	}
}
