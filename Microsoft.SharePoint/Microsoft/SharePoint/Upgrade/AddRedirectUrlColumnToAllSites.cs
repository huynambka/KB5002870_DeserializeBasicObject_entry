using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003189 RID: 12681
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.118.0")]
	internal class AddRedirectUrlColumnToAllSites : SPContentDatabaseAction
	{
		// Token: 0x17009CCB RID: 40139
		// (get) Token: 0x0601E63E RID: 124478 RVA: 0x00A79DD4 File Offset: 0x00A77FD4
		public override string Description
		{
			get
			{
				return "Add RedirectUrl to AllSites table.";
			}
		}

		// Token: 0x17009CCC RID: 40140
		// (get) Token: 0x0601E63F RID: 124479 RVA: 0x00A79DDB File Offset: 0x00A77FDB
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddRedirectUrlColumnToAllSites();
			}
		}
	}
}
