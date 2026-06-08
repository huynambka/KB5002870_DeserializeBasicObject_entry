using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032C4 RID: 12996
	[TargetSchemaVersion("16.0.8.0")]
	internal class AddMSSChangeLogCookiesLogLogTimeIndex : SPSearchDatabaseAction
	{
		// Token: 0x17009E58 RID: 40536
		// (get) Token: 0x0601EA76 RID: 125558 RVA: 0x00A89615 File Offset: 0x00A87815
		public override string Description
		{
			get
			{
				return "Add IX_MSSChangeLogCookiesLog_LogTime Index";
			}
		}

		// Token: 0x17009E59 RID: 40537
		// (get) Token: 0x0601EA77 RID: 125559 RVA: 0x00A8961C File Offset: 0x00A8781C
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSearchDatabaseUpgradeActions.AddMSSChangeLogCookiesLogLogTimeIndex();
			}
		}
	}
}
