using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200316A RID: 12650
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.14")]
	internal class WidenAllWebsCustomMasterUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009C8D RID: 40077
		// (get) Token: 0x0601E5E1 RID: 124385 RVA: 0x00A79B2A File Offset: 0x00A77D2A
		public override string Description
		{
			get
			{
				return "Widen AllWebs CustomMasterUrl to support 400 characters.";
			}
		}

		// Token: 0x17009C8E RID: 40078
		// (get) Token: 0x0601E5E2 RID: 124386 RVA: 0x00A79B31 File Offset: 0x00A77D31
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllWebsCustomMasterUrl400();
			}
		}
	}
}
