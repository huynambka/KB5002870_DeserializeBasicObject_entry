using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200313E RID: 12606
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.81.0")]
	internal class AddImmedSubsListWnsChannelIndexAction : SPContentDatabaseAction
	{
		// Token: 0x17009C36 RID: 39990
		// (get) Token: 0x0601E55D RID: 124253 RVA: 0x00A79747 File Offset: 0x00A77947
		public override string Description
		{
			get
			{
				return "Adds ImmedSubscriptions_SiteIdListIdWnsChannel index and TVF that uses it.";
			}
		}

		// Token: 0x17009C37 RID: 39991
		// (get) Token: 0x0601E55E RID: 124254 RVA: 0x00A7974E File Offset: 0x00A7794E
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddImmedSubsListWnsChannelIndex();
			}
		}
	}
}
