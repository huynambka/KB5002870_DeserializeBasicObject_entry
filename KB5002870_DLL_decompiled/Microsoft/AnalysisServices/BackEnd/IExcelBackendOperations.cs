namespace Microsoft.AnalysisServices.BackEnd;

public interface IExcelBackendOperations
{
	bool DeleteLinkedTable(string tableName);

	bool DeleteLastTableOnConnection(string tableName);
}
