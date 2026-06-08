using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003185 RID: 12677
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.116.0")]
	internal class AddListTemplateTypeToNavNodes : SPContentDatabaseAction
	{
		// Token: 0x17009CC3 RID: 40131
		// (get) Token: 0x0601E632 RID: 124466 RVA: 0x00A79D7C File Offset: 0x00A77F7C
		public override string Description
		{
			get
			{
				return "Add ListTemplateType column to NavNodes table.";
			}
		}

		// Token: 0x17009CC4 RID: 40132
		// (get) Token: 0x0601E633 RID: 124467 RVA: 0x00A79D83 File Offset: 0x00A77F83
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddListTemplateTypeToNavNodes();
			}
		}
	}
}
