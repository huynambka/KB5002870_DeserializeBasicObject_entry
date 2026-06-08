using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003115 RID: 12565
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.37.0")]
	internal class ChangeDocsEffectiveVersion : SPContentDatabaseAction
	{
		// Token: 0x17009BE5 RID: 39909
		// (get) Token: 0x0601E4E2 RID: 124130 RVA: 0x00A7932E File Offset: 0x00A7752E
		public override string Description
		{
			get
			{
				return "Change EffectiveVersion definition";
			}
		}

		// Token: 0x17009BE6 RID: 39910
		// (get) Token: 0x0601E4E3 RID: 124131 RVA: 0x00A79335 File Offset: 0x00A77535
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.ChangeDocsEffectiveVersion();
			}
		}
	}
}
