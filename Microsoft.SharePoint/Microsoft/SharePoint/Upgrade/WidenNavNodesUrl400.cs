using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200317A RID: 12666
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.30")]
	internal class WidenNavNodesUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009CAD RID: 40109
		// (get) Token: 0x0601E611 RID: 124433 RVA: 0x00A79C8A File Offset: 0x00A77E8A
		public override string Description
		{
			get
			{
				return "Widen NavNodes Url to support 400 characters.";
			}
		}

		// Token: 0x17009CAE RID: 40110
		// (get) Token: 0x0601E612 RID: 124434 RVA: 0x00A79C91 File Offset: 0x00A77E91
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenNavNodesUrl400();
			}
		}
	}
}
