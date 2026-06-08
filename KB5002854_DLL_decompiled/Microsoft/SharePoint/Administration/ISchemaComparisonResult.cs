namespace Microsoft.SharePoint.Administration;

internal interface ISchemaComparisonResult
{
	int DatabaseId { get; }

	string SchemaName { get; }

	string TableName { get; }

	string ColumnName { get; }
}
