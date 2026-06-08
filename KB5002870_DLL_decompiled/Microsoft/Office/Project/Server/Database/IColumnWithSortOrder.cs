namespace Microsoft.Office.Project.Server.Database;

public interface IColumnWithSortOrder
{
	string ColumnIdentifier { get; }

	bool IsAscending { get; }
}
