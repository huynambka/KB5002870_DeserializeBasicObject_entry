using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003103 RID: 12547
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.18.0")]
	internal class ADDTVF_AllDocVersions_PKPaged : SPContentDatabaseAction
	{
		// Token: 0x17009BC5 RID: 39877
		// (get) Token: 0x0601E4AC RID: 124076 RVA: 0x00A78BCD File Offset: 0x00A76DCD
		public override string Description
		{
			get
			{
				return "ADDTVF_AllDocVersions_PKPaged";
			}
		}

		// Token: 0x17009BC6 RID: 39878
		// (get) Token: 0x0601E4AD RID: 124077 RVA: 0x00A78BD4 File Offset: 0x00A76DD4
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.ADDTVF_AllDocVersions_PKPaged();
			}
		}
	}
}
