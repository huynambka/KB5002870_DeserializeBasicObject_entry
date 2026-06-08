using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003167 RID: 12647
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.11")]
	internal class WidenAllWebsAlternateCSSUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009C87 RID: 40071
		// (get) Token: 0x0601E5D8 RID: 124376 RVA: 0x00A79AE8 File Offset: 0x00A77CE8
		public override string Description
		{
			get
			{
				return "Widen AllWebs AlternateCSSUrl to support 400 characters.";
			}
		}

		// Token: 0x17009C88 RID: 40072
		// (get) Token: 0x0601E5D9 RID: 124377 RVA: 0x00A79AEF File Offset: 0x00A77CEF
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllWebsAlternateCSSUrl400();
			}
		}
	}
}
