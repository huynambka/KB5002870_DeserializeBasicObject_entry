using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031AE RID: 12718
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.153.0")]
	internal class EnsureSizeForQuotaTVPAction : SPContentDatabaseAction
	{
		// Token: 0x17009D15 RID: 40213
		// (get) Token: 0x0601E6AD RID: 124589 RVA: 0x00A7A102 File Offset: 0x00A78302
		public override string Description
		{
			get
			{
				return "Ensures tvpSizeForQuota is added.";
			}
		}

		// Token: 0x17009D16 RID: 40214
		// (get) Token: 0x0601E6AE RID: 124590 RVA: 0x00A7A109 File Offset: 0x00A78309
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSizeForQuotaTVP(true);
			}
		}
	}
}
