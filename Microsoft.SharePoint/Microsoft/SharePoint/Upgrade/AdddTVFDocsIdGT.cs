using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003119 RID: 12569
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.41.0")]
	internal class AdddTVFDocsIdGT : SPContentDatabaseAction
	{
		// Token: 0x17009BEC RID: 39916
		// (get) Token: 0x0601E4EE RID: 124142 RVA: 0x00A79418 File Offset: 0x00A77618
		public override string Description
		{
			get
			{
				return "Add  TVF_DocsIdGT";
			}
		}

		// Token: 0x17009BED RID: 39917
		// (get) Token: 0x0601E4EF RID: 124143 RVA: 0x00A7941F File Offset: 0x00A7761F
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.ADDTVFDocsIdGT();
			}
		}
	}
}
