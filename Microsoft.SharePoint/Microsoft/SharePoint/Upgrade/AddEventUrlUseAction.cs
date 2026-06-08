using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003135 RID: 12597
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.82.0")]
	internal class AddEventUrlUseAction : SPContentDatabaseAction
	{
		// Token: 0x17009C24 RID: 39972
		// (get) Token: 0x0601E542 RID: 124226 RVA: 0x00A79680 File Offset: 0x00A77880
		public override string Description
		{
			get
			{
				return "Add UrlUse column to EventReceivers table.";
			}
		}

		// Token: 0x17009C25 RID: 39973
		// (get) Token: 0x0601E543 RID: 124227 RVA: 0x00A79687 File Offset: 0x00A77887
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddEventUrlUse();
			}
		}
	}
}
