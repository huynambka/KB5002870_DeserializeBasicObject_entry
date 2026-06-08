using System;
using System.IO;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032BC RID: 12988
	internal abstract class SPSearchDatabaseAction : SPContentDatabaseExtensionUpgradeAction, ISchemaUpgradeAction
	{
		// Token: 0x0601EA5F RID: 125535 RVA: 0x00A89508 File Offset: 0x00A87708
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			ISchemaUpgradeAction schemaUpgradeActionDelegate = this.SchemaUpgradeActionDelegate;
			if (schemaUpgradeActionDelegate != null)
			{
				schemaUpgradeActionDelegate.UpdateSchema(schema, tw);
			}
		}
	}
}
