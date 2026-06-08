using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200311D RID: 12573
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.47.0")]
	internal class AddTVFDSPagedForDrain : SPContentDatabaseAction
	{
		// Token: 0x17009BF4 RID: 39924
		// (get) Token: 0x0601E4FA RID: 124154 RVA: 0x00A79470 File Offset: 0x00A77670
		public override string Description
		{
			get
			{
				return "Add AddTVFDSPagedForDrain";
			}
		}

		// Token: 0x17009BF5 RID: 39925
		// (get) Token: 0x0601E4FB RID: 124155 RVA: 0x00A79477 File Offset: 0x00A77677
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVFDSPagedForDrain();
			}
		}
	}
}
