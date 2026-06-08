using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003143 RID: 12611
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.86.0")]
	internal class AddFeaturesToActivateAsyncColumn : SPContentDatabaseAction
	{
		// Token: 0x17009C40 RID: 40000
		// (get) Token: 0x0601E56C RID: 124268 RVA: 0x00A797B5 File Offset: 0x00A779B5
		public override string Description
		{
			get
			{
				return "Add FeaturesToActivateAsync column to SiteMasters table.";
			}
		}

		// Token: 0x17009C41 RID: 40001
		// (get) Token: 0x0601E56D RID: 124269 RVA: 0x00A797BC File Offset: 0x00A779BC
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddFeaturesToActivateAsyncColumn();
			}
		}
	}
}
