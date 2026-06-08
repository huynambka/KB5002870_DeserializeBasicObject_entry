using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class EmptyUpgradeAction : ISchemaUpgradeAction
{
	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
	}
}
