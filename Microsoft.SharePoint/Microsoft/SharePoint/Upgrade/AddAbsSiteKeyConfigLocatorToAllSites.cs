using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003158 RID: 12632
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.108.0")]
	internal class AddAbsSiteKeyConfigLocatorToAllSites : SPContentDatabaseAction
	{
		// Token: 0x17009C69 RID: 40041
		// (get) Token: 0x0601E5AB RID: 124331 RVA: 0x00A7999E File Offset: 0x00A77B9E
		public override string Description
		{
			get
			{
				return "Add AbsSiteKeyConfigLocator Column To AllSites.";
			}
		}

		// Token: 0x17009C6A RID: 40042
		// (get) Token: 0x0601E5AC RID: 124332 RVA: 0x00A799A5 File Offset: 0x00A77BA5
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddAbsSiteKeyConfigLocatorToAllSites();
			}
		}
	}
}
