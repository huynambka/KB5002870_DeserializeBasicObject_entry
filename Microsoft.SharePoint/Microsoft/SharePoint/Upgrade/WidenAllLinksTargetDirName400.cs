using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003164 RID: 12644
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.8")]
	internal class WidenAllLinksTargetDirName400 : SPContentDatabaseAction
	{
		// Token: 0x17009C81 RID: 40065
		// (get) Token: 0x0601E5CF RID: 124367 RVA: 0x00A79AA6 File Offset: 0x00A77CA6
		public override string Description
		{
			get
			{
				return "Widen AllLinks TargetDirName to support 400 characters.";
			}
		}

		// Token: 0x17009C82 RID: 40066
		// (get) Token: 0x0601E5D0 RID: 124368 RVA: 0x00A79AAD File Offset: 0x00A77CAD
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllLinksTargetDirName400();
			}
		}
	}
}
