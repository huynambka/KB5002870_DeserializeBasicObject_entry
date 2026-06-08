using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200314A RID: 12618
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.94.0")]
	internal class AddLastWnsMessageSentTimeColumn : SPContentDatabaseAction
	{
		// Token: 0x17009C4E RID: 40014
		// (get) Token: 0x0601E581 RID: 124289 RVA: 0x00A7984F File Offset: 0x00A77A4F
		public override string Description
		{
			get
			{
				return "Add LastWnsMessageSentTime column to ImmedSubscriptions table.";
			}
		}

		// Token: 0x17009C4F RID: 40015
		// (get) Token: 0x0601E582 RID: 124290 RVA: 0x00A79856 File Offset: 0x00A77A56
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddLastWnsMessageSentTimeColumn();
			}
		}
	}
}
