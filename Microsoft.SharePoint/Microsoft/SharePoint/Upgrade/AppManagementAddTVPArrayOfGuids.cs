using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030D3 RID: 12499
	[TargetSchemaVersion("16.0.1.0")]
	internal class AppManagementAddTVPArrayOfGuids : AppManagementServiceDatabaseAction
	{
		// Token: 0x17009B7E RID: 39806
		// (get) Token: 0x0601E425 RID: 123941 RVA: 0x00A78425 File Offset: 0x00A76625
		public override string Description
		{
			get
			{
				return "Adding TVP tvpArrayOfGuids";
			}
		}

		// Token: 0x17009B7F RID: 39807
		// (get) Token: 0x0601E426 RID: 123942 RVA: 0x00A7842C File Offset: 0x00A7662C
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPAppManagementSqlSchemaUpgradeActions.AddArrayOfGuidsTVP();
			}
		}
	}
}
