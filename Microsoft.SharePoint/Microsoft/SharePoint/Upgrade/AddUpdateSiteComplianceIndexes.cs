using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031A3 RID: 12707
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.142.1")]
	internal class AddUpdateSiteComplianceIndexes : SPContentDatabaseAction
	{
		// Token: 0x17009CFF RID: 40191
		// (get) Token: 0x0601E68C RID: 124556 RVA: 0x00A7A010 File Offset: 0x00A78210
		public override string Description
		{
			get
			{
				return "Add extra index on ISComplianceTagUpdated column.";
			}
		}

		// Token: 0x17009D00 RID: 40192
		// (get) Token: 0x0601E68D RID: 124557 RVA: 0x00A7A017 File Offset: 0x00A78217
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddUpdatedComplianceTagIndex();
			}
		}
	}
}
