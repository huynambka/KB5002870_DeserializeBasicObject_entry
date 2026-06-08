using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003173 RID: 12659
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.23")]
	internal class WidenContentTypesResourceDir400 : SPContentDatabaseAction
	{
		// Token: 0x17009C9F RID: 40095
		// (get) Token: 0x0601E5FC RID: 124412 RVA: 0x00A79BF0 File Offset: 0x00A77DF0
		public override string Description
		{
			get
			{
				return "Widen ContentTypes ResourceDir to support 400 characters.";
			}
		}

		// Token: 0x17009CA0 RID: 40096
		// (get) Token: 0x0601E5FD RID: 124413 RVA: 0x00A79BF7 File Offset: 0x00A77DF7
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenContentTypesResourceDir400();
			}
		}
	}
}
