namespace Cobalt;

public class TableColumns
{
	public string[] HeaderNames { get; private set; }

	public int ColumnColunt => HeaderNames.Length;

	public TableColumns(params string[] headerNames)
	{
		HeaderNames = headerNames;
	}
}
