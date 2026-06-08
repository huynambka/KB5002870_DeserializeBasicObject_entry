using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003154 RID: 12628
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.104.0")]
	internal class AddLastPropertiesChangeColumnAndIndexToAllSitesAction : SPContentDatabaseAction
	{
		// Token: 0x17009C61 RID: 40033
		// (get) Token: 0x0601E59F RID: 124319 RVA: 0x00A79946 File Offset: 0x00A77B46
		public override string Description
		{
			get
			{
				return "Add LastPropertiesChange column and index to AllSites table.";
			}
		}

		// Token: 0x17009C62 RID: 40034
		// (get) Token: 0x0601E5A0 RID: 124320 RVA: 0x00A7994D File Offset: 0x00A77B4D
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddLastPropertiesChangeColumnAndIndexToAllSites();
			}
		}
	}
}
