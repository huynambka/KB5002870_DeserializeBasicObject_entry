using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200316D RID: 12653
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.17")]
	internal class WidenAllWebsSiteLogoUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009C93 RID: 40083
		// (get) Token: 0x0601E5EA RID: 124394 RVA: 0x00A79B6C File Offset: 0x00A77D6C
		public override string Description
		{
			get
			{
				return "Widen AllWebs SiteLogoUrl to support 400 characters.";
			}
		}

		// Token: 0x17009C94 RID: 40084
		// (get) Token: 0x0601E5EB RID: 124395 RVA: 0x00A79B73 File Offset: 0x00A77D73
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllWebsSiteLogoUrl400();
			}
		}
	}
}
