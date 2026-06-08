using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030F8 RID: 12536
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.6.0")]
	internal class AddEventCacheCols : SPContentDatabaseAction
	{
		// Token: 0x17009BAF RID: 39855
		// (get) Token: 0x0601E48B RID: 124043 RVA: 0x00A78ADB File Offset: 0x00A76CDB
		public override string Description
		{
			get
			{
				return "Add columns to EventCache.";
			}
		}

		// Token: 0x17009BB0 RID: 39856
		// (get) Token: 0x0601E48C RID: 124044 RVA: 0x00A78AE2 File Offset: 0x00A76CE2
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddEventCacheCols();
			}
		}
	}
}
