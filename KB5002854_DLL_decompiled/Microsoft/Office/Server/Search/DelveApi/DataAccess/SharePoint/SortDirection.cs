namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal sealed class SortDirection
{
	public static readonly SortDirection Ascending = new SortDirection("ascending");

	public static readonly SortDirection Descending = new SortDirection("descending");

	private readonly string value;

	private SortDirection(string value)
	{
		this.value = value;
	}

	public override string ToString()
	{
		return value;
	}
}
