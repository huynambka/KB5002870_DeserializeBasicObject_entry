using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003116 RID: 12566
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.38.0")]
	internal class AddSubSettingsCacheColumnsToAllSites : SPContentDatabaseAction
	{
		// Token: 0x17009BE7 RID: 39911
		// (get) Token: 0x0601E4E5 RID: 124133 RVA: 0x00A79344 File Offset: 0x00A77544
		public override string Description
		{
			get
			{
				return "Add subscription settings cache columns";
			}
		}

		// Token: 0x17009BE8 RID: 39912
		// (get) Token: 0x0601E4E6 RID: 124134 RVA: 0x00A7934B File Offset: 0x00A7754B
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddSubSettingsCacheColumnsToAllSites();
			}
		}
	}
}
