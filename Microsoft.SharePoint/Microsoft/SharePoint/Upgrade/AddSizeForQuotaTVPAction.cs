using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200313C RID: 12604
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.79.0")]
	internal class AddSizeForQuotaTVPAction : SPContentDatabaseAction
	{
		// Token: 0x17009C32 RID: 39986
		// (get) Token: 0x0601E557 RID: 124247 RVA: 0x00A7971A File Offset: 0x00A7791A
		public override string Description
		{
			get
			{
				return "Adds tvpSizeForQuota.";
			}
		}

		// Token: 0x17009C33 RID: 39987
		// (get) Token: 0x0601E558 RID: 124248 RVA: 0x00A79721 File Offset: 0x00A77921
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSizeForQuotaTVP(false);
			}
		}
	}
}
