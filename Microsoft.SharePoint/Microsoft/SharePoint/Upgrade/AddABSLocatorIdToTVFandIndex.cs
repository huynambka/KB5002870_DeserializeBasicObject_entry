using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200314C RID: 12620
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.96.0")]
	internal class AddABSLocatorIdToTVFandIndex : SPContentDatabaseAction
	{
		// Token: 0x17009C52 RID: 40018
		// (get) Token: 0x0601E587 RID: 124295 RVA: 0x00A7987B File Offset: 0x00A77A7B
		public override string Description
		{
			get
			{
				return "Add the ABSLocatorId to TVFs ,TVP, and indexes";
			}
		}

		// Token: 0x17009C53 RID: 40019
		// (get) Token: 0x0601E588 RID: 124296 RVA: 0x00A79882 File Offset: 0x00A77A82
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddABSLocatorIdToTVFandIndex();
			}
		}
	}
}
