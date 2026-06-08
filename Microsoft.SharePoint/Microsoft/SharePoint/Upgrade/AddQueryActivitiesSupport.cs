using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003190 RID: 12688
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.145.0")]
	internal class AddQueryActivitiesSupport : SPContentDatabaseAction
	{
		// Token: 0x17009CD9 RID: 40153
		// (get) Token: 0x0601E653 RID: 124499 RVA: 0x00A79E6E File Offset: 0x00A7806E
		public override string Description
		{
			get
			{
				return "Add support for querying activities.";
			}
		}

		// Token: 0x17009CDA RID: 40154
		// (get) Token: 0x0601E654 RID: 124500 RVA: 0x00A79E75 File Offset: 0x00A78075
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.QueryActivities();
			}
		}
	}
}
