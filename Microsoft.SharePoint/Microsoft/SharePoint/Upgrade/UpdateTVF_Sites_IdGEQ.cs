using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003105 RID: 12549
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.20.0")]
	internal class UpdateTVF_Sites_IdGEQ : SPContentDatabaseAction
	{
		// Token: 0x17009BC9 RID: 39881
		// (get) Token: 0x0601E4B2 RID: 124082 RVA: 0x00A78BF9 File Offset: 0x00A76DF9
		public override string Description
		{
			get
			{
				return "UpdateTVF_Sites_IdGEQ";
			}
		}

		// Token: 0x17009BCA RID: 39882
		// (get) Token: 0x0601E4B3 RID: 124083 RVA: 0x00A78C00 File Offset: 0x00A76E00
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.UpdateTVF_Sites_IdGEQ();
			}
		}
	}
}
