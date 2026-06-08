using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

public interface ISchemaUpgradeAction
{
	void UpdateSchema(SqlSchema schema, TextWriter tw);
}
