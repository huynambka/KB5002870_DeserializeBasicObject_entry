using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200311E RID: 12574
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.48.0")]
	internal class AddFlags2ToAllLists : SPContentDatabaseAction
	{
		// Token: 0x17009BF6 RID: 39926
		// (get) Token: 0x0601E4FD RID: 124157 RVA: 0x00A79486 File Offset: 0x00A77686
		public override string Description
		{
			get
			{
				return "Add tp_Flags2 column to AllSites.";
			}
		}

		// Token: 0x17009BF7 RID: 39927
		// (get) Token: 0x0601E4FE RID: 124158 RVA: 0x00A7948D File Offset: 0x00A7768D
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddFlags2ToAllLists();
			}
		}
	}
}
