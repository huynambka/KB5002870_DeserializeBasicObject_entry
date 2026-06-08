using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031AB RID: 12715
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.150.0")]
	internal class AddTVPDocComments : SPContentDatabaseAction
	{
		// Token: 0x17009D0F RID: 40207
		// (get) Token: 0x0601E6A4 RID: 124580 RVA: 0x00A7A0C0 File Offset: 0x00A782C0
		public override string Description
		{
			get
			{
				return "Add tvpDocComments.";
			}
		}

		// Token: 0x17009D10 RID: 40208
		// (get) Token: 0x0601E6A5 RID: 124581 RVA: 0x00A7A0C7 File Offset: 0x00A782C7
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVPDocComments();
			}
		}
	}
}
