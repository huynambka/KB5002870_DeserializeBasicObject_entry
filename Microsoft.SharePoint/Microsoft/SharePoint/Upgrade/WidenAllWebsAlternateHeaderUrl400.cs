using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003168 RID: 12648
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.12")]
	internal class WidenAllWebsAlternateHeaderUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009C89 RID: 40073
		// (get) Token: 0x0601E5DB RID: 124379 RVA: 0x00A79AFE File Offset: 0x00A77CFE
		public override string Description
		{
			get
			{
				return "Widen AllWebs AlternateHeaderUrl to support 400 characters.";
			}
		}

		// Token: 0x17009C8A RID: 40074
		// (get) Token: 0x0601E5DC RID: 124380 RVA: 0x00A79B05 File Offset: 0x00A77D05
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllWebsAlternateHeaderUrl400();
			}
		}
	}
}
