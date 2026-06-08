using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003177 RID: 12663
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.27")]
	internal class WidenEventReceiversDirName400 : SPContentDatabaseAction
	{
		// Token: 0x17009CA7 RID: 40103
		// (get) Token: 0x0601E608 RID: 124424 RVA: 0x00A79C48 File Offset: 0x00A77E48
		public override string Description
		{
			get
			{
				return "Widen EventReceivers DirName to support 400 characters.";
			}
		}

		// Token: 0x17009CA8 RID: 40104
		// (get) Token: 0x0601E609 RID: 124425 RVA: 0x00A79C4F File Offset: 0x00A77E4F
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenEventReceiversDirName400();
			}
		}
	}
}
