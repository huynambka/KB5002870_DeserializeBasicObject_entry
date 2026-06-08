using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003161 RID: 12641
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.5")]
	internal class WidenAllDocsLeafName400 : SPContentDatabaseAction
	{
		// Token: 0x17009C7B RID: 40059
		// (get) Token: 0x0601E5C6 RID: 124358 RVA: 0x00A79A64 File Offset: 0x00A77C64
		public override string Description
		{
			get
			{
				return "Widen AllDocs LeafName to support 400 characters.";
			}
		}

		// Token: 0x17009C7C RID: 40060
		// (get) Token: 0x0601E5C7 RID: 124359 RVA: 0x00A79A6B File Offset: 0x00A77C6B
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllDocsLeafName400();
			}
		}
	}
}
