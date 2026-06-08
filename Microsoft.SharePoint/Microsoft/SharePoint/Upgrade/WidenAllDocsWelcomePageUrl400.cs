using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003163 RID: 12643
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.7")]
	internal class WidenAllDocsWelcomePageUrl400 : SPContentDatabaseAction
	{
		// Token: 0x17009C7F RID: 40063
		// (get) Token: 0x0601E5CC RID: 124364 RVA: 0x00A79A90 File Offset: 0x00A77C90
		public override string Description
		{
			get
			{
				return "Widen AllDocs WelcomePageUrl to support 400 characters.";
			}
		}

		// Token: 0x17009C80 RID: 40064
		// (get) Token: 0x0601E5CD RID: 124365 RVA: 0x00A79A97 File Offset: 0x00A77C97
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllDocsWelcomePageUrl400();
			}
		}
	}
}
