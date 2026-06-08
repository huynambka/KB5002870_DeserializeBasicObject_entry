using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003122 RID: 12578
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.54.0")]
	internal class WidenAllDocsLeafName256 : SPContentDatabaseAction
	{
		// Token: 0x17009BFE RID: 39934
		// (get) Token: 0x0601E509 RID: 124169 RVA: 0x00A794DE File Offset: 0x00A776DE
		public override string Description
		{
			get
			{
				return "Widen AllDocs LeafName to 256.";
			}
		}

		// Token: 0x17009BFF RID: 39935
		// (get) Token: 0x0601E50A RID: 124170 RVA: 0x00A794E5 File Offset: 0x00A776E5
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllDocsLeafName256();
			}
		}
	}
}
