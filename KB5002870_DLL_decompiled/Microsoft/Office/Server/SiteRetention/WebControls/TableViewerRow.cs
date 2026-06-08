using System.Collections.Generic;

namespace Microsoft.Office.Server.SiteRetention.WebControls;

public class TableViewerRow : ITableViewerRow
{
	public string Id { get; private set; }

	public IEnumerable<string> Data { get; private set; }

	public IEnumerable<string> DisplayValues { get; private set; }

	public TableViewerRow(string id, IEnumerable<string> values, IEnumerable<string> dispValues)
	{
		Id = id;
		Data = values;
		DisplayValues = dispValues;
	}
}
