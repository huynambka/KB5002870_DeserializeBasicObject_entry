using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030FD RID: 12541
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.11.0")]
	internal class UpdateTVFLockHintsAllLinks_Site : SPContentDatabaseAction
	{
		// Token: 0x17009BB9 RID: 39865
		// (get) Token: 0x0601E49A RID: 124058 RVA: 0x00A78B49 File Offset: 0x00A76D49
		public override string Description
		{
			get
			{
				return "Update TVF LockHints for AllLinks_Site.";
			}
		}

		// Token: 0x17009BBA RID: 39866
		// (get) Token: 0x0601E49B RID: 124059 RVA: 0x00A78B50 File Offset: 0x00A76D50
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.UpdateTVF_AllLinks_Site();
			}
		}
	}
}
