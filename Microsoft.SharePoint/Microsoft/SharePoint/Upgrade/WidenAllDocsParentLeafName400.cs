using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003162 RID: 12642
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.6")]
	internal class WidenAllDocsParentLeafName400 : SPContentDatabaseAction
	{
		// Token: 0x17009C7D RID: 40061
		// (get) Token: 0x0601E5C9 RID: 124361 RVA: 0x00A79A7A File Offset: 0x00A77C7A
		public override string Description
		{
			get
			{
				return "Widen AllDocs ParentLeafName to support 400 characters.";
			}
		}

		// Token: 0x17009C7E RID: 40062
		// (get) Token: 0x0601E5CA RID: 124362 RVA: 0x00A79A81 File Offset: 0x00A77C81
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllDocsParentLeafName400();
			}
		}
	}
}
