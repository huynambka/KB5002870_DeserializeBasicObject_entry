namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class DataTableIdentifier
{
	internal string TableSchema { get; private set; }

	internal string TableName { get; private set; }

	internal string DatabaseName { get; private set; }

	internal string ServerName { get; private set; }

	internal DataTableIdentifier(string tableSchema, string tableName, string databaseName, string serverName)
	{
		TableSchema = tableSchema;
		TableName = tableName;
		DatabaseName = databaseName;
		ServerName = serverName;
	}
}
