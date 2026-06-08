using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200315C RID: 12636
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.0")]
	internal class WidenDatabaseInformationName260 : SPContentDatabaseAction
	{
		// Token: 0x17009C71 RID: 40049
		// (get) Token: 0x0601E5B7 RID: 124343 RVA: 0x00A799F6 File Offset: 0x00A77BF6
		public override string Description
		{
			get
			{
				return "Widen DatabaseInformation Name to 260 characters.";
			}
		}

		// Token: 0x17009C72 RID: 40050
		// (get) Token: 0x0601E5B8 RID: 124344 RVA: 0x00A799FD File Offset: 0x00A77BFD
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenDatabaseInformationName260();
			}
		}
	}
}
