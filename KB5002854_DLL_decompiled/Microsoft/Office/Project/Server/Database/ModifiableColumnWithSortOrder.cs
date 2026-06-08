namespace Microsoft.Office.Project.Server.Database;

internal class ModifiableColumnWithSortOrder : IColumnWithSortOrder
{
	public string ColumnIdentifier { get; set; }

	public bool IsAscending { get; set; }

	public ModifiableColumnWithSortOrder(IColumnWithSortOrder columnWithSortOrder)
	{
		ColumnIdentifier = columnWithSortOrder.ColumnIdentifier;
		IsAscending = columnWithSortOrder.IsAscending;
	}

	public ModifiableColumnWithSortOrder(string columnIdentifier, bool isAscending)
	{
		ColumnIdentifier = columnIdentifier;
		IsAscending = isAscending;
	}
}
