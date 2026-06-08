namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataTableLight
{
	string TableName { get; set; }

	string SchemaName { get; set; }

	TableType DataTableType { get; set; }

	string FriendlyName { get; set; }
}
