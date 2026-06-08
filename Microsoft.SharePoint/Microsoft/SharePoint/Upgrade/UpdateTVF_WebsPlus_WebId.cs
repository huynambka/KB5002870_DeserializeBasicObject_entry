using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200312A RID: 12586
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.62.0")]
	internal class UpdateTVF_WebsPlus_WebId : SPContentDatabaseAction
	{
		// Token: 0x17009C0E RID: 39950
		// (get) Token: 0x0601E521 RID: 124193 RVA: 0x00A7958E File Offset: 0x00A7778E
		public override string Description
		{
			get
			{
				return "Update TVF WebsPlus_WebId";
			}
		}

		// Token: 0x17009C0F RID: 39951
		// (get) Token: 0x0601E522 RID: 124194 RVA: 0x00A79595 File Offset: 0x00A77795
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.UpdateTVF_WebsPlus_WebId();
			}
		}
	}
}
