using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200316B RID: 12651
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.15")]
	internal class WidenAllWebsCustomizedCss400 : SPContentDatabaseAction
	{
		// Token: 0x17009C8F RID: 40079
		// (get) Token: 0x0601E5E4 RID: 124388 RVA: 0x00A79B40 File Offset: 0x00A77D40
		public override string Description
		{
			get
			{
				return "Widen AllWebs CustomizedCss to support 400 characters.";
			}
		}

		// Token: 0x17009C90 RID: 40080
		// (get) Token: 0x0601E5E5 RID: 124389 RVA: 0x00A79B47 File Offset: 0x00A77D47
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllWebsCustomizedCss400();
			}
		}
	}
}
