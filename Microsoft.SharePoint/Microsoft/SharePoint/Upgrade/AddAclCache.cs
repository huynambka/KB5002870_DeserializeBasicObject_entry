using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200319B RID: 12699
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.135.0")]
	internal class AddAclCache : SPContentDatabaseAction
	{
		// Token: 0x17009CEF RID: 40175
		// (get) Token: 0x0601E674 RID: 124532 RVA: 0x00A79F60 File Offset: 0x00A78160
		public override string Description
		{
			get
			{
				return "Add AclCache table.";
			}
		}

		// Token: 0x17009CF0 RID: 40176
		// (get) Token: 0x0601E675 RID: 124533 RVA: 0x00A79F67 File Offset: 0x00A78167
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddAclCacheTable();
			}
		}
	}
}
