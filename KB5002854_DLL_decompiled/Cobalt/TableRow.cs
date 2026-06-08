namespace Cobalt;

public class TableRow
{
	public object[] RowObjects { get; private set; }

	public int ColumnColunt => RowObjects.Length;

	public TableRow(params object[] rowObjects)
	{
		RowObjects = rowObjects;
	}
}
