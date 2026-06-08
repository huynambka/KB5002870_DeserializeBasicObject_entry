namespace Microsoft.Office.Project.Server.Database;

internal class ColumnWithSortOrder : IColumnWithSortOrder
{
	public string ColumnIdentifier { get; private set; }

	public bool IsAscending { get; private set; }

	public ColumnWithSortOrder(string columnIdentifier, bool isAscending)
	{
		ColumnIdentifier = columnIdentifier;
		IsAscending = isAscending;
	}
}
