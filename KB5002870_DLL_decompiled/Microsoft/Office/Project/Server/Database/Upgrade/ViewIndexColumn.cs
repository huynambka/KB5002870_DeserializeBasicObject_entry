namespace Microsoft.Office.Project.Server.Database.Upgrade;

internal class ViewIndexColumn : IColumnWithSortOrder
{
	public string ColumnIdentifier { get; set; }

	public bool IsAscending { get; set; }
}
