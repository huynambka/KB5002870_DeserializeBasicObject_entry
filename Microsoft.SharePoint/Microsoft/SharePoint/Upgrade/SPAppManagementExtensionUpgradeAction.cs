using System;
using System.IO;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030E4 RID: 12516
	internal abstract class SPAppManagementExtensionUpgradeAction : SPContentDatabaseExtensionUpgradeAction, ISchemaUpgradeAction
	{
		// Token: 0x0601E456 RID: 123990 RVA: 0x00A78824 File Offset: 0x00A76A24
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
