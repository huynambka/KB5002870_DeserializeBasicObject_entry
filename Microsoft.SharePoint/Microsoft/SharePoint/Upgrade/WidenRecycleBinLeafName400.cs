using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200317D RID: 12669
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.33")]
	internal class WidenRecycleBinLeafName400 : SPContentDatabaseAction
	{
		// Token: 0x17009CB3 RID: 40115
		// (get) Token: 0x0601E61A RID: 124442 RVA: 0x00A79CCC File Offset: 0x00A77ECC
		public override string Description
		{
			get
			{
				return "Widen RecycleBin LeafName to support 400 characters.";
			}
		}

		// Token: 0x17009CB4 RID: 40116
		// (get) Token: 0x0601E61B RID: 124443 RVA: 0x00A79CD3 File Offset: 0x00A77ED3
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenRecycleBinLeafName400();
			}
		}
	}
}
