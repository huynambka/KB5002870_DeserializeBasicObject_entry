using System;
using System.IO;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031E6 RID: 12774
	internal abstract class SPGlobalExtensionUpgradeAction : SPContentDatabaseExtensionUpgradeAction, ISchemaUpgradeAction
	{
		// Token: 0x0601E771 RID: 124785 RVA: 0x00A7D98C File Offset: 0x00A7BB8C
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
