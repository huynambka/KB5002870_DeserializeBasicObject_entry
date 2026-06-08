using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200313A RID: 12602
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.77.0")]
	internal class AddOriginatorIdColumn : SPContentDatabaseAction
	{
		// Token: 0x17009C2E RID: 39982
		// (get) Token: 0x0601E551 RID: 124241 RVA: 0x00A796EE File Offset: 0x00A778EE
		public override string Description
		{
			get
			{
				return "Add OriginatorId column to AllDocs table.";
			}
		}

		// Token: 0x17009C2F RID: 39983
		// (get) Token: 0x0601E552 RID: 124242 RVA: 0x00A796F5 File Offset: 0x00A778F5
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddOriginatorIdColumn();
			}
		}
	}
}
