using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class AddTableUpgradeAction : ISchemaUpgradeAction
{
	private Table Table { get; set; }

	public AddTableUpgradeAction(Table table)
	{
		Table = table;
	}

	private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
	{
		SPDataAccessPermissionManager permMgr = new SPDataAccessPermissionManager(schema.SchemaName);
		schema.GenerateNewTable(Table, tw, permMgr, upgrade: true);
	}

	public void UpdateSchema(SqlSchema schema, TextWriter tw)
	{
		schema.Tables.Add(Table.Name, Table);
		if (tw != null)
		{
			GenerateUpgradeScript(schema, tw);
		}
	}
}
