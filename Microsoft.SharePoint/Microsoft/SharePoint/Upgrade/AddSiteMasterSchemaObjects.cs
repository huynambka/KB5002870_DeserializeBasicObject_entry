using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030F9 RID: 12537
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.7.0")]
	internal class AddSiteMasterSchemaObjects : SPContentDatabaseAction
	{
		// Token: 0x17009BB1 RID: 39857
		// (get) Token: 0x0601E48E RID: 124046 RVA: 0x00A78AF1 File Offset: 0x00A76CF1
		public override string Description
		{
			get
			{
				return "Add SiteMasters schema objects.";
			}
		}

		// Token: 0x17009BB2 RID: 39858
		// (get) Token: 0x0601E48F RID: 124047 RVA: 0x00A78AF8 File Offset: 0x00A76CF8
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSiteMastersTable();
			}
		}
	}
}
