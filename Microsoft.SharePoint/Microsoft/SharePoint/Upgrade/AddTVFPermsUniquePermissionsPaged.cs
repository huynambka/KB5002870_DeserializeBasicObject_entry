using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200318A RID: 12682
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.119.0")]
	internal class AddTVFPermsUniquePermissionsPaged : SPContentDatabaseAction
	{
		// Token: 0x17009CCD RID: 40141
		// (get) Token: 0x0601E641 RID: 124481 RVA: 0x00A79DEA File Offset: 0x00A77FEA
		public override string Description
		{
			get
			{
				return "Add TVF Perms Unique Permissions Paged";
			}
		}

		// Token: 0x17009CCE RID: 40142
		// (get) Token: 0x0601E642 RID: 124482 RVA: 0x00A79DF1 File Offset: 0x00A77FF1
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVFPermsUniquePermissionsPaged();
			}
		}
	}
}
