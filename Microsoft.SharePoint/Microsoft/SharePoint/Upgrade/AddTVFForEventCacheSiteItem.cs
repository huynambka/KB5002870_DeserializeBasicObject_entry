using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003145 RID: 12613
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.89.0")]
	internal class AddTVFForEventCacheSiteItem : SPContentDatabaseAction
	{
		// Token: 0x17009C44 RID: 40004
		// (get) Token: 0x0601E572 RID: 124274 RVA: 0x00A797E1 File Offset: 0x00A779E1
		public override string Description
		{
			get
			{
				return "Add TVF function for Event Cache Web query.";
			}
		}

		// Token: 0x17009C45 RID: 40005
		// (get) Token: 0x0601E573 RID: 124275 RVA: 0x00A797E8 File Offset: 0x00A779E8
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVF_EventCache_SiteGEQIdLTId();
			}
		}
	}
}
