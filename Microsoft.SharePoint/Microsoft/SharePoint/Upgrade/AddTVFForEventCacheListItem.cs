using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003139 RID: 12601
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.76.0")]
	internal class AddTVFForEventCacheListItem : SPContentDatabaseAction
	{
		// Token: 0x17009C2C RID: 39980
		// (get) Token: 0x0601E54E RID: 124238 RVA: 0x00A796D8 File Offset: 0x00A778D8
		public override string Description
		{
			get
			{
				return "Add TVF function for Event Cache List query.";
			}
		}

		// Token: 0x17009C2D RID: 39981
		// (get) Token: 0x0601E54F RID: 124239 RVA: 0x00A796DF File Offset: 0x00A778DF
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVF_EventCache_ListGEQIdLTId();
			}
		}
	}
}
