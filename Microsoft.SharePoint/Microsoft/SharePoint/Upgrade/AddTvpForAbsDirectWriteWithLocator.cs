using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200318D RID: 12685
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.122.0")]
	internal class AddTvpForAbsDirectWriteWithLocator : SPContentDatabaseAction
	{
		// Token: 0x17009CD3 RID: 40147
		// (get) Token: 0x0601E64A RID: 124490 RVA: 0x00A79E2C File Offset: 0x00A7802C
		public override string Description
		{
			get
			{
				return "Adds a TVP to use with Abs direct write to write the AbsLocatorId";
			}
		}

		// Token: 0x17009CD4 RID: 40148
		// (get) Token: 0x0601E64B RID: 124491 RVA: 0x00A79E33 File Offset: 0x00A78033
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDirectWriteAbsWithLocator();
			}
		}
	}
}
