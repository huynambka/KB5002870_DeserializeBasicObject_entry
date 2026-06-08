using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003183 RID: 12675
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.99")]
	internal class WidenWelcomeNamesLeafName400 : SPContentDatabaseAction
	{
		// Token: 0x17009CBF RID: 40127
		// (get) Token: 0x0601E62C RID: 124460 RVA: 0x00A79D50 File Offset: 0x00A77F50
		public override string Description
		{
			get
			{
				return "Widen WelcomeNames LeafName to support 400 characters.";
			}
		}

		// Token: 0x17009CC0 RID: 40128
		// (get) Token: 0x0601E62D RID: 124461 RVA: 0x00A79D57 File Offset: 0x00A77F57
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenWelcomeNamesLeafName400();
			}
		}
	}
}
