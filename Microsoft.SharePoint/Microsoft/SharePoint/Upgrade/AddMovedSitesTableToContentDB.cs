using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200319A RID: 12698
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.134.0")]
	internal class AddMovedSitesTableToContentDB : SPContentDatabaseAction
	{
		// Token: 0x17009CED RID: 40173
		// (get) Token: 0x0601E671 RID: 124529 RVA: 0x00A79F4A File Offset: 0x00A7814A
		public override string Description
		{
			get
			{
				return "Add MovedSites table, TVFs.";
			}
		}

		// Token: 0x17009CEE RID: 40174
		// (get) Token: 0x0601E672 RID: 124530 RVA: 0x00A79F51 File Offset: 0x00A78151
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddMovedSitesTable();
			}
		}
	}
}
