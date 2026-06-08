using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003166 RID: 12646
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.10")]
	internal class WidenAllUserDataCopySource400 : SPContentDatabaseAction
	{
		// Token: 0x17009C85 RID: 40069
		// (get) Token: 0x0601E5D5 RID: 124373 RVA: 0x00A79AD2 File Offset: 0x00A77CD2
		public override string Description
		{
			get
			{
				return "Widen AllUserData tp_CopySource to support 400 characters.";
			}
		}

		// Token: 0x17009C86 RID: 40070
		// (get) Token: 0x0601E5D6 RID: 124374 RVA: 0x00A79AD9 File Offset: 0x00A77CD9
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllUserDataCopySource400();
			}
		}
	}
}
