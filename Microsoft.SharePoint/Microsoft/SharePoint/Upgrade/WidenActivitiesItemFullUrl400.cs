using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200315F RID: 12639
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.3")]
	internal class WidenActivitiesItemFullUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009C77 RID: 40055
		// (get) Token: 0x0601E5C0 RID: 124352 RVA: 0x00A79A38 File Offset: 0x00A77C38
		public override string Description
		{
			get
			{
				return "Widen Activities ItemFullUrl to support 400 characters.";
			}
		}

		// Token: 0x17009C78 RID: 40056
		// (get) Token: 0x0601E5C1 RID: 124353 RVA: 0x00A79A3F File Offset: 0x00A77C3F
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenActivitiesItemFullUrl400();
			}
		}
	}
}
