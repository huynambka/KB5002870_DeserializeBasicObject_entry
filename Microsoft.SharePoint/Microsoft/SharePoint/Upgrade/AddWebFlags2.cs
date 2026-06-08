using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003198 RID: 12696
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.132.0")]
	internal class AddWebFlags2 : SPContentDatabaseAction
	{
		// Token: 0x17009CE9 RID: 40169
		// (get) Token: 0x0601E66B RID: 124523 RVA: 0x00A79F1E File Offset: 0x00A7811E
		public override string Description
		{
			get
			{
				return "Adds Flags2 column to AllWebs table.";
			}
		}

		// Token: 0x17009CEA RID: 40170
		// (get) Token: 0x0601E66C RID: 124524 RVA: 0x00A79F25 File Offset: 0x00A78125
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddWebFlags2();
			}
		}
	}
}
