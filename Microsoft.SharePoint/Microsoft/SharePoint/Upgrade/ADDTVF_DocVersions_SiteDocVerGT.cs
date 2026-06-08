using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003104 RID: 12548
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.19.0")]
	internal class ADDTVF_DocVersions_SiteDocVerGT : SPContentDatabaseAction
	{
		// Token: 0x17009BC7 RID: 39879
		// (get) Token: 0x0601E4AF RID: 124079 RVA: 0x00A78BE3 File Offset: 0x00A76DE3
		public override string Description
		{
			get
			{
				return "ADDTVF_DocVersions_SiteDocVerGT";
			}
		}

		// Token: 0x17009BC8 RID: 39880
		// (get) Token: 0x0601E4B0 RID: 124080 RVA: 0x00A78BEA File Offset: 0x00A76DEA
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.ADDTVF_DocVersions_SiteDocVerGT();
			}
		}
	}
}
