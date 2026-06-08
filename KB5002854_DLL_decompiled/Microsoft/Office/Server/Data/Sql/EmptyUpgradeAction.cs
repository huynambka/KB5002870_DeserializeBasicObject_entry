using System.IO;

namespace Microsoft.Office.Server.Data.Sql;

internal class EmptyUpgradeAction : ISchemaUpgradeAction
{
	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
	}
}
