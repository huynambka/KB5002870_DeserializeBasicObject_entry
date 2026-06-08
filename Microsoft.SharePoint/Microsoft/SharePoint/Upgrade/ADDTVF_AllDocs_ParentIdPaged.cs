using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003102 RID: 12546
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.17.0")]
	internal class ADDTVF_AllDocs_ParentIdPaged : SPContentDatabaseAction
	{
		// Token: 0x17009BC3 RID: 39875
		// (get) Token: 0x0601E4A9 RID: 124073 RVA: 0x00A78BB7 File Offset: 0x00A76DB7
		public override string Description
		{
			get
			{
				return "ADDTVF_AllDocs_ParentIdPaged";
			}
		}

		// Token: 0x17009BC4 RID: 39876
		// (get) Token: 0x0601E4AA RID: 124074 RVA: 0x00A78BBE File Offset: 0x00A76DBE
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.ADDTVF_AllDocs_ParentIdPaged();
			}
		}
	}
}
