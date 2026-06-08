using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200311B RID: 12571
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.45.0")]
	internal class AddDynamicClaimCacheToUserInfoNoDuplicate : SPContentDatabaseAction
	{
		// Token: 0x17009BF0 RID: 39920
		// (get) Token: 0x0601E4F4 RID: 124148 RVA: 0x00A79444 File Offset: 0x00A77644
		public override string Description
		{
			get
			{
				return "Add columns to the UserInfo table to support caching a principal's dynamic claims.";
			}
		}

		// Token: 0x17009BF1 RID: 39921
		// (get) Token: 0x0601E4F5 RID: 124149 RVA: 0x00A7944B File Offset: 0x00A7764B
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDynamicClaimCacheToUserInfo();
			}
		}
	}
}
