namespace Microsoft.Office.Server.SiteRetention.WebControls;

public class TableViewerHeader
{
	public string Caption { get; set; }

	public string Class { get; set; }

	public string CellClass { get; set; }

	public TableViewerHeader(string caption)
	{
		Caption = caption;
	}
}
