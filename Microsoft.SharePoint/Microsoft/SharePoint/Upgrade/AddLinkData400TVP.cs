using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200315E RID: 12638
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.2")]
	internal class AddLinkData400TVP : SPContentDatabaseAction
	{
		// Token: 0x17009C75 RID: 40053
		// (get) Token: 0x0601E5BD RID: 124349 RVA: 0x00A79A22 File Offset: 0x00A77C22
		public override string Description
		{
			get
			{
				return "Widen link data TVP to support 400 characters.";
			}
		}

		// Token: 0x17009C76 RID: 40054
		// (get) Token: 0x0601E5BE RID: 124350 RVA: 0x00A79A29 File Offset: 0x00A77C29
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddLinkData400TVP();
			}
		}
	}
}
