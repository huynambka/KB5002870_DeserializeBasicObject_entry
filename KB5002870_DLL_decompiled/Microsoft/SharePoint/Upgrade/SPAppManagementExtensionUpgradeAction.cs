using System.IO;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPAppManagementExtensionUpgradeAction : SPContentDatabaseExtensionUpgradeAction, ISchemaUpgradeAction
{
	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
		SchemaUpgradeActionDelegate?.UpdateSchema(schema, tw);
	}
}
