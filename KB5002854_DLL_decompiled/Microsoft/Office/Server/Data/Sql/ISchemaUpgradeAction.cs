using System.IO;

namespace Microsoft.Office.Server.Data.Sql;

public interface ISchemaUpgradeAction
{
	void UpdateSchema(SqlSchema schema, TextWriter tw);
}
